using AutoMapper;

namespace Services
{
    public class ConvertModelService
    {
        public static Dictionary<string, IMapper> AllMapper = [];

        //private static IMapper MapperForAccBDM;
        public static object lockDic = new();

        private static IMapper ConfigMapp<Tsrc, Tdes>()
        {
            var SrcType = typeof(Tsrc);
            var DesType = typeof(Tdes);
            var key = SrcType.Name + ":" + DesType.Name;
            lock (lockDic)
            {
                if (AllMapper.TryGetValue(key, out IMapper? value))
                {
                    return value;
                }
                else
                {
                    var config = new MapperConfiguration(cfg => cfg.CreateMap<Tsrc, Tdes>());
                    var Mapper = config.CreateMapper();
                    AllMapper.Add(key, Mapper);
                    return Mapper;
                }
            }
        }

        public static Tdes ToDes<Tsrc, Tdes>(Tsrc myItem)
        {
            //nTaskLoc
            //TaskDTO
            //_ = typeof(Tsrc);
            //_ = typeof(Tdes);
            var mapper = ConfigMapp<Tsrc, Tdes>();
            return mapper.Map<Tdes>(myItem);
            //return MapperForAccBDM.Map<AccBDM>(MyAcc);
        }


    }
}