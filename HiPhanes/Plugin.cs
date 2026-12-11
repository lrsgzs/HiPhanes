using ClassIsland.Core.Abstractions.Services;
using ClassIsland.Core.Enums;

namespace HiPhanes;

/// <summary>
/// 插件工具集
/// </summary>
public static class Plugin
{
    /// <summary>
    /// 目标插件是否已安装
    /// </summary>
    /// <param name="pkgId">插件 id</param>
    /// <param name="version">最低插件版本 (可选)</param>
    /// <returns>true 表示已安装，false 表示未安装或版本低于需求</returns>
    public static bool IsPluginLoaded(string pkgId, Version? version = null)
    {
        return IPluginService.LoadedPlugins
                             .Any(info => info.LoadStatus == PluginLoadStatus.Loaded &&
                                          info.Manifest.Id == pkgId &&
                                          new Version(info.Manifest.Version) >= version);
    }
}