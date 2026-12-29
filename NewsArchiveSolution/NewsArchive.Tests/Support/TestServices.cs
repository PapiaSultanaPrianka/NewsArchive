using AutoMapper;
using BLL.Mapping;
using DAL.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace NewsArchive.Tests.Support
{
    public static class TestServices
    {
        private static readonly Lazy<IMapper> SharedMapper = new(() =>
            new ServiceCollection().AddLogging().AddAutoMapper(typeof(MappingProfile)).BuildServiceProvider().GetRequiredService<IMapper>());

        public static IMapper Mapper => SharedMapper.Value;
    }

    public class FakeFactory
    {
        public Fake<IArticleRepository> Articles { get; }
        public Fake<IUserRepository> Users { get; }
        public IDataAccessFactory Instance { get; }

        public FakeFactory()
        {
            var (articles, a) = Fake<IArticleRepository>.Create();
            var (users, u) = Fake<IUserRepository>.Create();
            Articles = a;
            Users = u;

            var (factory, f) = Fake<IDataAccessFactory>.Create();
            f.On(nameof(IDataAccessFactory.GetArticleRepository), _ => articles)
             .On(nameof(IDataAccessFactory.GetUserRepository), _ => users);
            Instance = factory;
        }
    }
}
