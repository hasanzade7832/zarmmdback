using DataAccess;
using DM;
using Variables;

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

		private Store GetOrCreateStore()
		{
			var store = _storeRepository.First();

			if (store != null)
			{
				return store;
			}

			store = new Store
			{
				Name = "IR-Zar",
				AboutUs = null,
				Status = Enums.StoreStatus.Offline
			};

			_storeRepository.Insert(store);
			return store;
		}

		public Store SetStoreStatus(Enums.StoreStatus status)
		{
			var store = GetOrCreateStore();
			store.Status = status;
			_storeRepository.Update(store);
			return store;
		}

		public Store SetOffline()
		{
			var store = GetOrCreateStore();
			store.Status = Enums.StoreStatus.Offline;
			_storeRepository.Update(store);
			return store;
		}

		public Store SetOnline()
		{
			var store = GetOrCreateStore();
			store.Status = Enums.StoreStatus.Online;
			_storeRepository.Update(store);
			return store;
		}

		public Store SetDeactive()
		{
			var store = GetOrCreateStore();
			store.Status = Enums.StoreStatus.Deactive;
			_storeRepository.Update(store);
			return store;
		}
	}
}