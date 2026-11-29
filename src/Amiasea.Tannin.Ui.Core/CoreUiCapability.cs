using Amiasea.Tannin.Contract.Common.Abstractions;
using System.Reflection;

namespace Amiasea.Tannin.Ui.Core;

public class CoreUiCapability : IUiCapability
{
    public string DisplayName => "Core";
    public string BaseRoute => "/core";
    public string IconCss => "bi bi-box-seam";
    public int Order => 1;
    public Assembly ComponentAssembly => typeof(CoreUiCapability).Assembly;
}
