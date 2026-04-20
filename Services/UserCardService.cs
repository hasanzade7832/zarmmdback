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
using static Variables.Enums;


namespace Services
{
    public class UserCardService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<UserCard> _userCardRepository;
        private readonly JwtService _jwtService;

        public UserCardService(IRepository<User> userRepository, JwtService jwtService, IRepository<UserCard> userCardRepository)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _userCardRepository = userCardRepository;
        }


        public List<UserCard> UserCardsList(Guid userID)
        {
            var userCardsList = _userCardRepository.Where(uc => uc.UserID == userID && uc.IsVisible == true);

            return [.. userCardsList];
        }


        public UserCard AddUserCard(Guid userID, string cardNumber)
        {
            if (cardNumber.Length != 16 || !cardNumber.All(char.IsDigit)) 
            {
                throw new InvalidOperationException("Card is not valid");
            }

            var userCard = _userCardRepository.FirstOrDefault(c => c.CardNumber == cardNumber && c.IsVisible == true);

            if (userCard != null)
            {
                throw new InvalidOperationException("This card already existed");
            }
           
            var newUserCard = new UserCard
            {
                UserID = userID,
                CardNumber = cardNumber,
                CardName = null, // CardName & ShabaNumber: An API must be called for card valodation
                ShabaNumber = null,
                CardStatus = CardStatus.Verified // for Demo, after adding a card, the status will be 'Verified'.
                                                 // this section must be filled after card validation.
            };

            _userCardRepository.Insert(newUserCard);

            return newUserCard;
        }


        public UserCard DeleteUserCard(Guid cardID, Guid userID)
        {
            var userCard = _userCardRepository.FirstOrDefault(c => c.ID == cardID && c.UserID == userID && c.IsVisible == true);

            if (userCard == null)
            {
                throw new InvalidOperationException("Card not found");
            }

            var deletedCard = _userCardRepository.Delete(userCard);

            return deletedCard;
        }
    }
}
