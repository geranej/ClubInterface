using System;

namespace ClubInterface
{
    interface IClub
    {
        //Properties
        public int PersonalId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //Methods
        public string Fullname();
    }
    class Program
    {
        class Club : IClub
        {
            public int PersonalId { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string? ClubName { get; set; }
            public int ClubId { get; set; }
            public string? MeetingRoom { get; set; }
            public Club()
            {
                PersonalId = 0;
                FirstName = string.Empty;
                LastName = string.Empty;
                ClubName= string.Empty;
                ClubId = 0;
                MeetingRoom = string.Empty;
            }
            public Club(int personalId, string firstName, string lastName, string? clubName, int clubId, string? meetingRoom)
            {
                PersonalId = personalId;
                FirstName = firstName;
                LastName = lastName;
                ClubName = clubName;
                ClubId = clubId;
                MeetingRoom = meetingRoom;
            }
            public string Fullname()
            { 
                return FirstName + " " + LastName; 
            }
            public void DisplayClub(Club club)
            {
               Console.WriteLine($"Club Member: {club.Fullname()} \nMemberID: {club.PersonalId}" +
                    $"\nClub: {club.ClubName} \nClubID: {club.ClubId} \nMeeting Room:{club.MeetingRoom}");
            }
        }

        static void Main(string[] args)
        {
            Club corvetteClub = new Club(101, "Jay", "Miller", "Corvette Collectors", 194201, "West Building Parking Lot");
            corvetteClub.DisplayClub(corvetteClub);
            
        }
    }
}