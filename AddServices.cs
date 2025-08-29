using Microsoft.Extensions.DependencyInjection;
using yuni.ViewModel;

namespace yuni
{
    /// <summary>
    /// ServiceCollection にサービスを追加する拡張メソッドを表します。
    /// </summary>
    internal static class AddServices
    {
        /// <summary>
        /// ViewModel を追加します。
        /// </summary>
        /// <param name="services">追加先の IServiceCollection。</param>
        /// <returns>メッセンジャーが追加された IServiceCollection。</returns>
        public static IServiceCollection AddViewCoreServices(this IServiceCollection services) =>
            services.AddSingleton<MainViewModel>()
                .AddSingleton<TodoViewModel>();
    }
}