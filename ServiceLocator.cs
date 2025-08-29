using Microsoft.Extensions.DependencyInjection;
using System;
using yuni.ViewModel;

namespace yuni
{
    internal class ServiceLocator
    {
        /// <summary>
        /// ServiceLocator クラスの新しいインスタンスを初期化します。
        /// </summary>
        public ServiceLocator()
        {
            ServiceCollection serviceCollection = new();
            _ = serviceCollection
                .AddViewCoreServices();

            Provider = serviceCollection.BuildServiceProvider();
        }

        /// <summary>
        /// MainViewModel を取得します。
        /// </summary>
        public MainViewModel MainViewModel => Provider.GetRequiredService<MainViewModel>();

        /// <summary>
        /// TodoViewModel を取得します。
        /// </summary>
        public TodoViewModel TodoViewModel => Provider.GetRequiredService<TodoViewModel>();

        /// <summary>
        /// IServiceProvider を取得します。
        /// </summary>
        private IServiceProvider Provider { get; }
    }
}