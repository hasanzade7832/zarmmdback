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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Services
{
    public class StoreService
    {
        private readonly IRepository<Store> _storeRepository;

        public StoreService(IRepository<Store> storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public Store AddStore(Store storeRequest)
        {
            _storeRepository.Insert(storeRequest);

            return storeRequest;
        }

        public Store? GetStore()

        {
            return _storeRepository.First();
        }

        public Store SetStoreStatus(Enums.StoreStatus status)

        {
            var store = _storeRepository.First()!;

            store.Status = status;

            _storeRepository.Update(store);

            return store;
        }

        public Store SetOffline()

        {
            var store = _storeRepository.First()!;

            store.Status = Enums.StoreStatus.Offline;

            _storeRepository.Update(store);

            return store;
        }

        public Store SetOnline()
        {

            var store = _storeRepository.First()!;

            store.Status = Enums.StoreStatus.Online;

            _storeRepository.Update(store);

            return store;
        }

        public Store SetDeactive()
        {
            var store = _storeRepository.First()!;

            store.Status = Enums.StoreStatus.Deactive;

            _storeRepository.Update(store);

            return store;
        }
    }
}
