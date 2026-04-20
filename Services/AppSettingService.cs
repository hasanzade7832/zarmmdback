using BM;
using DataAccess;
using DM;
using DM.Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Variables;

namespace Services
{
    public class AppSettingService
    {
        private readonly IRepository<AppSetting> _appSettingRepository;

        public AppSettingService(IRepository<AppSetting> appSettingRepository)
        {
            _appSettingRepository = appSettingRepository;
        }

        public AppSetting InitializeSetting()
        {
            var newSetting = new AppSetting
            {
                ID = Guid.NewGuid(),
                MarketStatus = false,
            };

            _appSettingRepository.Insert(newSetting);

            return newSetting;
        }

        public AppSetting GetSetting()
        {
            return _appSettingRepository.First() ?? InitializeSetting();
        }

        public AppSetting OpenMarket()
        {

            var setting = _appSettingRepository.First()!;

            setting.MarketStatus = true;

            _appSettingRepository.Update(setting);
            
            return setting;
        }

        public AppSetting CloseMarket()
        {
            var setting = _appSettingRepository.First()!;

            setting.MarketStatus = false;

            _appSettingRepository.Update(setting);

            return setting;
        }
    }
}
