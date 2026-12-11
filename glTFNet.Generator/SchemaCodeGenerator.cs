using System.Numerics;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using glTFNet.Generator.Analyser;
using glTFNet.Generator.Definitions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Formatter = Microsoft.CodeAnalysis.Formatting.Formatter;

namespace glTFNet.Generator;

/// <summary>
///     The C# code generator for the exported types of the <see cref="SchemaAnalyser"/>. 
/// </summary>
/// <param name="rootPath">The root directory to write the C# type files to.</param>
/// <param name="rootNamespace">The root namespace of the exported type files.</param>
/// <param name="jsonConverterNamespace">The namespace where the JSON converters are located.</param>
/// <param name="jsonConverterNames">The class names of the JSON converters.</param>
public class SchemaCodeGenerator(
    string rootPath,
    string rootNamespace,
    string jsonConverterNamespace,
    string[] jsonConverterNames)
{
    // Class types
    private static readonly NativeTypeDefinition SerializableAttribute = new(typeof(SerializableAttribute));
    private static readonly NativeTypeDefinition JsonIgnoreAttribute = new(typeof(JsonIgnoreAttribute));
    private static readonly NativeTypeDefinition EnumMember = new(typeof(EnumMemberAttribute));
    private static readonly NativeTypeDefinition JsonConverterAttribute = new(typeof(JsonConverterAttribute));

    // Serializer context types
    private static readonly NativeTypeDefinition JsonSerializerContext = new(typeof(JsonSerializerContext));
    private static readonly NativeTypeDefinition JsonSerializableAttribute = new(typeof(JsonSerializableAttribute));

    private static readonly NativeTypeDefinition JsonSourceGenerationOptionsAttribute =
        new(typeof(JsonSourceGenerationOptionsAttribute));

    private static readonly NativeTypeDefinition JsonKnownNamingPolicy = new(typeof(JsonKnownNamingPolicy));

    private static readonly string[] DefaultUsings = ["System", "System.Collections.Generic"];

    /// <summary>
    ///     The current type context.
    /// </summary>
    private ContextDefinition _context = ContextDefinition.Empty;

    /// <summary>
    ///     Exports all schema files to the given directory.
    /// </summary>
    /// <param name="types">The types to generate.</param>
    public async Task WriteModelTypes(IEnumerable<ITypeDefinition> types)
    {
        foreach (var type in types) await WriteModelType(type);
    }

    /// <summary>
    ///     Exports a schema file to the given directory.
    /// </summary>
    /// <param name="type">The type to generate.</param>
    public async Task WriteModelType(ITypeDefinition type)
    {
        var outputPath = GetNamespacePath(type.Namespace);
        Directory.CreateDirectory(outputPath);

        // Generate the code unit.
        var codeUnit = CreateCodeFromType(type);
        if (codeUnit is null)
            return;

        var fileName = $"{type.Name}.cs";
        var filePath = Path.Combine(outputPath, fileName);
        await WriteCodeUnitToFile(codeUnit, filePath);
    }

    /// <summary>
    ///     Exports a JSON serializer context containing all referenced types.
    /// </summary>
    /// <param name="types">The list of generated types added to the serializer.</param>
    /// <param name="serializerClassName">The class name of the JSON serializer context.</param>
    /// <param name="serializerNamespace">The namespace of the JSON serializer context.</param>
    public async Task WriteJsonSerializerContext(IReadOnlyList<ITypeDefinition> types, string serializerClassName,
        string serializerNamespace)
    {
        var outputPath = GetNamespacePath(serializerNamespace);
        Directory.CreateDirectory(outputPath);

        // Generate the code unit.
        var codeUnit = CreateCodeForJsonSerializerContext(types, serializerClassName, serializerNamespace);

        var fileName = $"{serializerClassName}.cs";
        var filePath = Path.Combine(outputPath, fileName);
        await WriteCodeUnitToFile(codeUnit, filePath);
    }

    /// <summary>
    ///     Generates a code unit from the given schema type.
    /// </summary>
    /// <param name="type">The type to generate.</param>
    /// <returns>Returns the whole compilation unit of the type.</returns>
    private CompilationUnitSyntax? CreateCodeFromType(ITypeDefinition type)
    {
        _context = new ContextDefinition
        {
            Namespace = type.Namespace,
            Usings = new List<string>(DefaultUsings)
        };

        return type switch
        {
            ClassDefinition schemaClass => CreateCodeFromClass(schemaClass),
            EnumDefinition schemaEnum => CreateCodeFromEnum(schemaEnum),
            _ => null
        };
    }

    /// <summary>
    ///     Returns the output path for the given namespace.
    /// </summary>
    /// <param name="ns">The namespace.</param>
    /// <returns>Returns the output path to the namespace.</returns>
    private string GetNamespacePath(string ns)
    {
        if (ns.StartsWith(rootNamespace))
        {
            ns = ns[rootNamespace.Length..];
            if (ns.StartsWith('.')) ns = ns[1..];
        }

        return Path.Combine(rootPath, ns.Replace('.', '/'));
    }

    #region Enum

    /// <summary>
    ///     Generates a code class from the given schema type.
    /// </summary>
    /// <param name="type">The class type to generate.</param>
    /// <returns>Returns the whole compilation unit of the class.</returns>
    private CompilationUnitSyntax CreateCodeFromEnum(EnumDefinition type)
    {
        var unit = SyntaxFactory.CompilationUnit();

        var schemaNamespace = SyntaxFactory.FileScopedNamespaceDeclaration(SyntaxFactory.ParseName(type.Namespace));
        schemaNamespace = AddAutoGeneratedHeader(schemaNamespace);

        var schemaEnum = SyntaxFactory.EnumDeclaration(type.Name)
            .AddModifiers(SyntaxFactory.Token(SyntaxKind.PublicKeyword));

        var typeJsonStringEnumMemberConverter =
            new ReferenceDefinition("JsonStringEnumMemberConverter", jsonConverterNamespace);

        // Adding the string enum converter
        if (type.Type.Is<string>())
            schemaEnum = schemaEnum.AddAttributeLists(
                SyntaxFactory.AttributeList(
                    SyntaxFactory.SingletonSeparatedList(JsonConverterAttribute.AsAttributeSyntax(_context)
                        .WithArgumentList(SyntaxFactory.AttributeArgumentList()
                            .AddArguments(SyntaxFactory.AttributeArgument(
                                SyntaxFactory.TypeOfExpression(
                                    typeJsonStringEnumMemberConverter.MakeGenericType(type).AsTypeSyntax(_context))
                            ))))));

        // Adding all values
        foreach (var value in type.Values)
        {
            var schemaEnumMember = SyntaxFactory.EnumMemberDeclaration(value.Name);

            // Adding integer value
            if (value.IntegerValue.HasValue)
                schemaEnumMember = schemaEnumMember.WithEqualsValue(
                    SyntaxFactory.EqualsValueClause(
                        SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression,
                            SyntaxFactory.Literal(value.IntegerValue.Value))));

            // Adding [StringEnumMemberName("JSON_VALUE")]
            if (value.StringValue is not null)
                schemaEnumMember = schemaEnumMember.AddAttributeLists(
                    SyntaxFactory.AttributeList(
                        SyntaxFactory.SingletonSeparatedList(EnumMember
                            .AsAttributeSyntax(_context)
                            .WithArgumentList(SyntaxFactory.AttributeArgumentList()
                                .AddArguments(SyntaxFactory.AttributeArgument(
                                    SyntaxFactory.NameEquals(nameof(EnumMemberAttribute.Value)), null,
                                    SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression,
                                        SyntaxFactory.Literal(value.StringValue))))))));

            // Adding documentation
            schemaEnumMember = AddDocumentationSummery(schemaEnumMember, value.Description);

            schemaEnum = schemaEnum.AddMembers(schemaEnumMember);
        }

        schemaNamespace = schemaNamespace.AddMembers(schemaEnum);
        unit = unit.AddMembers(schemaNamespace);
        return unit;
    }

    #endregion Enum

    #region Serializer context

    /// <summary>
    ///     Generates the code for the JSON serializer context containing all known types.
    /// </summary>
    /// <param name="types">The list of types to serialize.</param>
    /// <param name="className">The JSON serializer class name.</param>
    /// <param name="ns">The JSON serializer namespace.</param>
    /// <returns></returns>
    private CompilationUnitSyntax CreateCodeForJsonSerializerContext(IReadOnlyList<ITypeDefinition> types,
        string className, string ns)
    {
        _context = new ContextDefinition
        {
            Namespace = ns,
            Usings = new List<string>(DefaultUsings)
        };


        var unit = SyntaxFactory.CompilationUnit();

        var contextNamespace = SyntaxFactory.FileScopedNamespaceDeclaration(SyntaxFactory.ParseName(ns));
        contextNamespace = AddAutoGeneratedHeader(contextNamespace);

        var contextClass = SyntaxFactory.ClassDeclaration(className)
            .AddModifiers(SyntaxFactory.Token(SyntaxKind.PublicKeyword),
                SyntaxFactory.Token(SyntaxKind.PartialKeyword));

        var jsonConverters = jsonConverterNames.Select(name => new ReferenceDefinition(name, jsonConverterNamespace));

        // Adding [JsonSourceGenerationOptions]
        contextClass = contextClass.AddAttributeLists(
            SyntaxFactory.AttributeList(
                SyntaxFactory.SingletonSeparatedList(JsonSourceGenerationOptionsAttribute
                    .AsAttributeSyntax(_context)
                    .WithArgumentList(SyntaxFactory.AttributeArgumentList()
                        .AddArguments(
                            // Adding PropertyNamingPolicy = 
                            SyntaxFactory.AttributeArgument(
                                    SyntaxFactory.NameEquals(nameof(System.Text.Json.Serialization
                                        .JsonSourceGenerationOptionsAttribute
                                        .PropertyNamingPolicy)), null,
                                    SyntaxFactory.MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        JsonKnownNamingPolicy.AsTypeSyntax(_context),
                                        SyntaxFactory.IdentifierName(nameof(System.Text.Json.Serialization
                                            .JsonKnownNamingPolicy.CamelCase))
                                    ))
                                .WithLeadingTrivia(SyntaxFactory.CarriageReturnLineFeed),
                            // Adding Converters = [ ... ]
                            SyntaxFactory.AttributeArgument(
                                    SyntaxFactory.NameEquals(nameof(System.Text.Json.Serialization
                                        .JsonSourceGenerationOptionsAttribute.Converters)),
                                    null,
                                    SyntaxFactory.CollectionExpression(
                                        SyntaxFactory.SeparatedList<CollectionElementSyntax>(jsonConverters.Select(c =>
                                            SyntaxFactory
                                                .ExpressionElement(
                                                    SyntaxFactory.TypeOfExpression(c.AsTypeSyntax(_context)))))))
                                .WithLeadingTrivia(SyntaxFactory.CarriageReturnLineFeed)
                        )))));

        // Adding [TypeJsonSerializable(typeof(T))]
        foreach (var type in types)
            contextClass = contextClass.AddAttributeLists(
                SyntaxFactory.AttributeList(
                    SyntaxFactory.SingletonSeparatedList(JsonSerializableAttribute.AsAttributeSyntax(_context)
                        .WithArgumentList(SyntaxFactory.AttributeArgumentList()
                            .AddArguments(SyntaxFactory.AttributeArgument(
                                SyntaxFactory.TypeOfExpression(type.AsTypeSyntax(_context))))))));

        // Adding parent class
        contextClass =
            contextClass.AddBaseListTypes(
                SyntaxFactory.SimpleBaseType(JsonSerializerContext.AsTypeSyntax(_context)));


        contextNamespace = contextNamespace.AddMembers(contextClass);
        unit = unit.AddMembers(contextNamespace);
        return unit;
    }

    #endregion Serializer context

    #region Utils

    /// <summary>
    ///     Writes the given code unit to the given file path and formats it.
    /// </summary>
    /// <param name="codeUnit">The code to write.</param>
    /// <param name="filePath">The file path of the C# file.</param>
    private static async Task WriteCodeUnitToFile(CompilationUnitSyntax codeUnit, string filePath)
    {
        var fileName = Path.GetFileName(filePath);

        // Formating code
        using var workspace = new AdhocWorkspace();
        var project = workspace.AddProject("Generator", LanguageNames.CSharp);
        var document = workspace.AddDocument(project.Id, fileName, SourceText.From(""));
        document = document.WithSyntaxRoot(codeUnit);
        document = await Formatter.FormatAsync(document);
        var formattedRoot = (await document.GetSyntaxRootAsync())!;

        // Writing to output
        await using var textWriter = File.CreateText(filePath);
        formattedRoot.WriteTo(textWriter);
    }

    #endregion Utils

    #region Class

    /// <summary>
    ///     Generates a code class from the given schema type.
    /// </summary>
    /// <param name="type">The class type to generate.</param>
    /// <returns>Returns the whole compilation unit of the class.</returns>
    private CompilationUnitSyntax CreateCodeFromClass(ClassDefinition type)
    {
        var unit = SyntaxFactory.CompilationUnit();

        var schemaNamespace = SyntaxFactory.FileScopedNamespaceDeclaration(SyntaxFactory.ParseName(type.Namespace));
        schemaNamespace = AddAutoGeneratedHeader(schemaNamespace);

        var schemaClass = SyntaxFactory.ClassDeclaration(type.Name)
            .AddModifiers(SyntaxFactory.Token(SyntaxKind.PublicKeyword));

        // Adding [Serializable]
        schemaClass = schemaClass.AddAttributeLists(
            SyntaxFactory.AttributeList(
                SyntaxFactory.SingletonSeparatedList(SerializableAttribute.AsAttributeSyntax(_context))));

        // Inheritance
        if (type.ParentClassType is not null)
            schemaClass =
                schemaClass.AddBaseListTypes(SyntaxFactory.SimpleBaseType(type.ParentClassType.AsTypeSyntax(_context)));

        // Adding comments to class
        schemaClass = AddDocumentationSummery(schemaClass, type.Description);

        // Adding properties
        foreach (var property in type.Properties) schemaClass = AddPropertyFromSchema(schemaClass, property);

        schemaNamespace = schemaNamespace.AddMembers(schemaClass);
        unit = unit.AddMembers(schemaNamespace);
        return unit;
    }

    /// <summary>
    ///     Adds a schema property to the class definition.
    /// </summary>
    /// <param name="schemaClass">The class declaration to add the property to.</param>
    /// <param name="property">The property to add.</param>
    /// <returns>Returns the modified class declaration.</returns>
    private ClassDeclarationSyntax AddPropertyFromSchema(ClassDeclarationSyntax schemaClass,
        PropertyDefinition property)
    {
        // Building property header
        var propertyTokens = new List<SyntaxToken>
        {
            SyntaxFactory.Token(SyntaxKind.PublicKeyword)
        };
        if (property.IsRequired) propertyTokens.Add(SyntaxFactory.Token(SyntaxKind.RequiredKeyword));

        var isNullable = !property.IsRequired;

        // Creating the property with default getter and setter.
        var propertyUnit = SyntaxFactory
            .PropertyDeclaration(
                isNullable ? property.Type.AsNullable().AsTypeSyntax(_context) : property.Type.AsTypeSyntax(_context),
                property.Name)
            .AddModifiers(propertyTokens.ToArray())
            .AddAccessorListAccessors(
                SyntaxFactory.AccessorDeclaration(SyntaxKind.GetAccessorDeclaration)
                    .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken)),
                SyntaxFactory.AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                    .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken)))
            .WithTrailingTrivia(SyntaxFactory.CarriageReturnLineFeed);

        // Adding the default value for non-nullable properties
        var defaultExpression = GetExpressionSyntaxFromJsonNode(property.Default, property.Type);
        if (!isNullable && defaultExpression is not null)
            propertyUnit = propertyUnit
                .WithInitializer(SyntaxFactory.EqualsValueClause(defaultExpression))
                .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken));

        // Adding comments to property
        propertyUnit = AddDocumentationSummery(propertyUnit, property.Description);

        schemaClass = schemaClass.AddMembers(propertyUnit);

        // Adding a second expression for nullable default values
        if (isNullable && defaultExpression is not null)
        {
            propertyUnit = SyntaxFactory
                .PropertyDeclaration(property.Type.AsTypeSyntax(_context), $"{property.Name}OrDefault")
                .AddAttributeLists(SyntaxFactory.AttributeList(
                    SyntaxFactory.SingletonSeparatedList(JsonIgnoreAttribute.AsAttributeSyntax(_context))))
                .AddModifiers(SyntaxFactory.Token(SyntaxKind.PublicKeyword))
                .WithExpressionBody(SyntaxFactory.ArrowExpressionClause(SyntaxFactory.BinaryExpression(
                    SyntaxKind.CoalesceExpression, SyntaxFactory.IdentifierName(property.Name), defaultExpression)))
                .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken))
                .WithTrailingTrivia(SyntaxFactory.CarriageReturnLineFeed);

            propertyUnit = AddDocumentationInheritDoc(propertyUnit, property.Name);

            schemaClass = schemaClass.AddMembers(propertyUnit);
        }

        return schemaClass;
    }

    #endregion Class

    #region Value expression

    /// <summary>
    ///     Gets the expression syntax from the given JSON value.
    /// </summary>
    /// <param name="jsonNode">The JSON value.</param>
    /// <param name="property">The target property type name.</param>
    /// <returns>Returns an expression for this value if possible.</returns>
    private ExpressionSyntax? GetExpressionSyntaxFromJsonNode(JsonNode? jsonNode, IDefinition property)
    {
        if (jsonNode is null) return null;

        // Handle enum type
        if (property is EnumDefinition schemaEnum && jsonNode is JsonValue jsonValue)
        {
            jsonValue.TryGetValue<int?>(out var integerValue);
            jsonValue.TryGetValue<string>(out var stringValue);

            // Find matching enum value
            foreach (var value in schemaEnum.Values)
                if (value.IntegerValue == integerValue && value.StringValue == stringValue)
                    return SyntaxFactory.MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression,
                        SyntaxFactory.IdentifierName(schemaEnum.GetName(_context)),
                        SyntaxFactory.IdentifierName(value.Name)
                    );
        }

        return jsonNode.GetValueKind() switch
        {
            JsonValueKind.Null => SyntaxFactory.LiteralExpression(SyntaxKind.NullLiteralExpression),
            JsonValueKind.False => SyntaxFactory.LiteralExpression(SyntaxKind.FalseLiteralExpression),
            JsonValueKind.True => SyntaxFactory.LiteralExpression(SyntaxKind.TrueLiteralExpression),
            JsonValueKind.String => SyntaxFactory.LiteralExpression(SyntaxKind.StringLiteralExpression,
                SyntaxFactory.Literal(jsonNode.GetValue<string>())),
            JsonValueKind.Number when property.Is<float>() => SyntaxFactory.LiteralExpression(
                SyntaxKind.NumericLiteralExpression, SyntaxFactory.Literal(jsonNode.GetValue<float>())),
            JsonValueKind.Number => SyntaxFactory.LiteralExpression(SyntaxKind.NumericLiteralExpression,
                SyntaxFactory.Literal(jsonNode.GetValue<int>())),
            JsonValueKind.Array when property.Is<Vector2>() && jsonNode.AsArray().Count == 2 => SyntaxFactory
                .ImplicitObjectCreationExpression()
                .WithArgumentList(GetVectorArgumentListFromArray(jsonNode.AsArray(), Definition.Single)),
            JsonValueKind.Array when property.Is<Vector3>() && jsonNode.AsArray().Count == 3 => SyntaxFactory
                .ImplicitObjectCreationExpression()
                .WithArgumentList(GetVectorArgumentListFromArray(jsonNode.AsArray(), Definition.Single)),
            JsonValueKind.Array when (property.Is<Vector4>() || property.Is<Quaternion>()) &&
                                     jsonNode.AsArray().Count == 4 => SyntaxFactory.ImplicitObjectCreationExpression()
                .WithArgumentList(GetVectorArgumentListFromArray(jsonNode.AsArray(), Definition.Single)),
            JsonValueKind.Array when property.Is<Matrix4x4>() && jsonNode.AsArray().Count == 16 => SyntaxFactory
                .ImplicitObjectCreationExpression()
                .WithArgumentList(GetVectorArgumentListFromArray(jsonNode.AsArray(), Definition.Single)),
            _ => null
        };
    }

    /// <summary>
    ///     Creates an argument list from the given JSON value.
    /// </summary>
    /// <param name="jsonArray">The JSON values.</param>
    /// <param name="property">The target property type for all values.</param>
    /// <returns>Returns the argument list.</returns>
    private ArgumentListSyntax GetVectorArgumentListFromArray(JsonArray jsonArray, IDefinition property)
    {
        var argumentList = SyntaxFactory.ArgumentList();

        foreach (var jsonNode in jsonArray)
            argumentList =
                argumentList.AddArguments(
                    SyntaxFactory.Argument(GetExpressionSyntaxFromJsonNode(jsonNode!, property)!));

        return argumentList;
    }

    #endregion Value expression

    #region Documentation

    /// <summary>
    ///     Adds a &lt;summery&gt; documentation comment on the given node.
    /// </summary>
    /// <param name="syntaxNode">The node to add the documentation comment.</param>
    /// <param name="summery">The summery text.</param>
    /// <typeparam name="TSyntax">The syntax node type.</typeparam>
    /// <returns>Returns the modified syntax node.</returns>
    private static TSyntax AddDocumentationSummery<TSyntax>(TSyntax syntaxNode, string? summery)
        where TSyntax : SyntaxNode
    {
        if (string.IsNullOrEmpty(summery)) return syntaxNode;

        var tokens = new List<SyntaxToken>();
        foreach (var line in summery.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            tokens.Add(SyntaxFactory.XmlTextNewLine(Environment.NewLine));
            tokens.Add(SyntaxFactory.XmlTextLiteral(line.Trim()));
        }

        tokens.Add(SyntaxFactory.XmlTextNewLine(Environment.NewLine));

        var comment = SyntaxFactory.DocumentationCommentTrivia(SyntaxKind.SingleLineDocumentationCommentTrivia)
            .AddContent(
                SyntaxFactory.XmlSummaryElement(SyntaxFactory.List<XmlNodeSyntax>()
                    .Add(SyntaxFactory.XmlText().AddTextTokens(tokens.ToArray()))
                )
            )
            .WithLeadingTrivia(SyntaxFactory.DocumentationCommentExterior("/// "));

        return syntaxNode.WithLeadingTrivia(SyntaxFactory.Trivia(comment), SyntaxFactory.ElasticCarriageReturnLineFeed);
    }

    /// <summary>
    ///     Adds a &lt;inheritdoc&gt; documentation comment on the given node.
    /// </summary>
    /// <param name="syntaxNode">The node to add the documentation comment.</param>
    /// <param name="cref">The optional cref.</param>
    /// <typeparam name="TSyntax">The syntax node type.</typeparam>
    /// <returns>Returns the modified syntax node.</returns>
    private static TSyntax AddDocumentationInheritDoc<TSyntax>(TSyntax syntaxNode, string? cref)
        where TSyntax : SyntaxNode
    {
        var attributes = SyntaxFactory.List<XmlAttributeSyntax>();

        if (!string.IsNullOrEmpty(cref))
            attributes =
                attributes.Add(
                    SyntaxFactory.XmlCrefAttribute(SyntaxFactory.NameMemberCref(SyntaxFactory.ParseTypeName(cref))));

        var comment = SyntaxFactory.DocumentationCommentTrivia(SyntaxKind.SingleLineDocumentationCommentTrivia)
            .AddContent(
                SyntaxFactory.XmlEmptyElement(SyntaxFactory.XmlName("inheritdoc"), attributes)
            )
            .WithLeadingTrivia(SyntaxFactory.DocumentationCommentExterior("/// "));

        return syntaxNode.WithLeadingTrivia(SyntaxFactory.Trivia(comment), SyntaxFactory.ElasticCarriageReturnLineFeed);
    }

    /// <summary>
    ///     Adds a comment to the file to indicate this file was generated and adds preprocessing parameters to avoid warning.
    /// </summary>
    /// <param name="syntaxNode">The node to add the comment.</param>
    /// <typeparam name="TSyntax">The syntax node type.</typeparam>
    /// <returns>Returns the modified syntax node.</returns>
    private static TSyntax AddAutoGeneratedHeader<TSyntax>(TSyntax syntaxNode) where TSyntax : SyntaxNode
    {
        // Adding auto-generated comment
        return syntaxNode
            .WithLeadingTrivia(SyntaxFactory.TriviaList(
                SyntaxFactory.Comment("// <auto-generated/>"),
                SyntaxFactory.CarriageReturnLineFeed,
                SyntaxFactory.PreprocessingMessage("#nullable enable"),
                SyntaxFactory.CarriageReturnLineFeed,
                SyntaxFactory.PreprocessingMessage("#pragma warning disable CS1591"),
                SyntaxFactory.CarriageReturnLineFeed));
    }

    #endregion Documentation
}