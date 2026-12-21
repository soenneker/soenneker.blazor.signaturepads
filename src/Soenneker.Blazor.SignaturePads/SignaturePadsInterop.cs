using System.Text.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Soenneker.Blazor.Extensions.IJSObjectReferences;
using Soenneker.Asyncs.Initializers;
using Soenneker.Blazor.SignaturePads.Configuration;
using Soenneker.Blazor.SignaturePads.Dtos;
using Soenneker.Blazor.Utils.ModuleImport.Abstract;
using Soenneker.Blazor.Utils.ResourceLoader.Abstract;
using Soenneker.Extensions.CancellationTokens;
using Soenneker.Utils.CancellationScopes;
using Soenneker.Blazor.SignaturePads.Abstract;

namespace Soenneker.Blazor.SignaturePads;

/// <inheritdoc cref="ISignaturePadsInterop"/>
public sealed class SignaturePadsInterop : ISignaturePadsInterop
{
    private static readonly object _nullJson = JsonElement.Parse("null"u8);
    private static readonly object _true = true;
    private static readonly object _false = false;

    private const string _modulePath = "./_content/Soenneker.Blazor.SignaturePads/js/signaturepadsinterop.min.js";
    private const string _cdnScriptPath = "https://cdn.jsdelivr.net/npm/signature_pad@5.1.4/dist/signature_pad.umd.min.js";
    private const string _cdnScriptIntegrity = "sha256-461lE1AFUIPo9jXQdZi8Opbx574HWXe0kGfSiAMGavQ=";
    private const string _globalVariable = "SignaturePad";
    private const string _jsCreate = "create";
    private const string _jsCreateResizeObserver = "createResizeObserver";
    private const string _jsDestroyResizeObserver = "destroyResizeObserver";
    private const string _jsDestroy = "destroy";
    private const string _jsClear = "clear";
    private const string _jsIsEmpty = "isEmpty";
    private const string _jsToDataUrl = "toDataUrl";
    private const string _jsToSvg = "toSvg";
    private const string _jsToData = "toData";
    private const string _jsFromData = "fromData";
    private const string _jsFromDataUrl = "fromDataUrl";
    private const string _jsRedraw = "redraw";
    private const string _jsOn = "on";
    private const string _jsOff = "off";
    private const string _jsSetOptions = "setOptions";

    private readonly IResourceLoader _resourceLoader;
    private readonly IModuleImportUtil _moduleImportUtil;
    private readonly AsyncInitializer _initializer;
    private readonly CancellationScope _cancellationScope = new();

    private bool _disposed;

    public SignaturePadsInterop(IResourceLoader resourceLoader, IModuleImportUtil moduleImportUtil)
    {
        _resourceLoader = resourceLoader;
        _moduleImportUtil = moduleImportUtil;
        _initializer = new AsyncInitializer(InitializeModule);
    }

    private async ValueTask InitializeModule(CancellationToken cancellationToken)
    {
        await _resourceLoader.LoadScriptAndWaitForVariable(_cdnScriptPath, _globalVariable, _cdnScriptIntegrity, cancellationToken: cancellationToken);

        _ = await _moduleImportUtil.GetContentModuleReference(_modulePath, cancellationToken);
    }

    private ValueTask EnsureInitialized(CancellationToken cancellationToken)
    {
        return _initializer.Init(cancellationToken);
    }

    public async ValueTask Initialize(CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
            await EnsureInitialized(linked);
    }

    public async ValueTask Create(ElementReference elementReference, string elementId, SignaturePadOptions? options = null, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsCreate, linked, elementReference, elementId, options is null ? _nullJson : JsonSerializer.SerializeToElement(options, InteropJsonContext.Default.SignaturePadOptions));
        }
    }

    public async ValueTask CreateResizeObserver(string elementId, bool preserveDrawingOnResize = true, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsCreateResizeObserver, linked, elementId, preserveDrawingOnResize ? _true : _false);
        }
    }

    public async ValueTask DestroyResizeObserver(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsDestroyResizeObserver, linked, elementId);
        }
    }

    public async ValueTask Destroy(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsDestroy, linked, elementId);
        }
    }

    public async ValueTask Clear(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsClear, linked, elementId);
        }
    }

    public async ValueTask<bool> IsEmpty(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            return await module.InvokeWithContextAsync<bool>(_jsIsEmpty, linked, elementId);
        }
    }

    public async ValueTask<string> ToDataUrl(string elementId, string type = "image/png", double? encoderOptions = null, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            return await module.InvokeWithContextAsync<string>(_jsToDataUrl, linked, elementId, type, encoderOptions);
        }
    }

    public async ValueTask<string> ToSvg(string elementId, SignaturePadSvgOptions? options = null, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            return await module.InvokeWithContextAsync<string>(_jsToSvg, linked, elementId, options is null ? _nullJson : JsonSerializer.SerializeToElement(options, InteropJsonContext.Default.SignaturePadSvgOptions));
        }
    }

    public async ValueTask<IReadOnlyList<SignaturePadPointGroup>> ToData(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            List<SignaturePadPointGroup>? data = await module.InvokeWithContextAsync(_jsToData, InteropJsonContext.Default.ListSignaturePadPointGroup, linked, elementId);
            return data ?? [];
        }
    }

    public async ValueTask FromData(string elementId, IReadOnlyList<SignaturePadPointGroup> data, bool clear = true, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsFromData, linked, elementId, JsonSerializer.SerializeToElement(data, InteropJsonContext.Default.IReadOnlyListSignaturePadPointGroup), clear ? _true : _false);
        }
    }

    public async ValueTask FromDataUrl(string elementId, string dataUrl, SignaturePadDataUrlOptions? options = null, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsFromDataUrl, linked, elementId, dataUrl, options is null ? _nullJson : JsonSerializer.SerializeToElement(options, InteropJsonContext.Default.SignaturePadDataUrlOptions));
        }
    }

    public async ValueTask Redraw(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsRedraw, linked, elementId);
        }
    }

    public async ValueTask On(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsOn, linked, elementId);
        }
    }

    public async ValueTask Off(string elementId, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsOff, linked, elementId);
        }
    }

    public async ValueTask SetOptions(string elementId, SignaturePadOptions options, CancellationToken cancellationToken = default)
    {
        CancellationToken linked = _cancellationScope.CancellationToken.Link(cancellationToken, out CancellationTokenSource? source);

        using (source)
        {
            await EnsureInitialized(linked);
            IJSObjectReference module = await _moduleImportUtil.GetContentModuleReference(_modulePath, linked);
            await module.InvokeVoidWithContextAsync(_jsSetOptions, linked, elementId, options is null ? _nullJson : JsonSerializer.SerializeToElement(options, InteropJsonContext.Default.SignaturePadOptions));
        }
    }

    /// <summary>
    /// Asynchronously releases resources used by the current instance.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;

        await _cancellationScope.DisposeAsync();
        await _initializer.DisposeAsync();
        await _moduleImportUtil.DisposeContentModule(_modulePath);
    }
}
