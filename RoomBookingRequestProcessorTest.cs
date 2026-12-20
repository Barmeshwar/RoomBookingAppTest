using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Shouldly;
using RoomBookingApp.Core.Model;
using RoomBookingApp.Core.Processors;
using RoomBookingApp.Core.DataServices;
using Moq;
using RoomBookingApp.Domain.BaseModels;
using RoomBookingApp.Core.Enums;
using RoomBookingApp.Domain;

namespace RoomBookingApp.Core.Tests
{
    public class RoomBookingRequestProcessorTest
    {

        private RoomBookingRequestProcessor _processor;
        private RoomBookingRequest _request;
        private Mock<IRoomBookingService> _roomBookingServiceMock;
        private List<Room> _availableRooms;
        public RoomBookingRequestProcessorTest()
        {
            // Arrange

            _request = new RoomBookingRequest
            {
                FullName = "John Doe",
                Email = "john.doe@example.com",
                Date = DateTime.Now.AddHours(1)
            };
            _availableRooms = new List<Room>() { new Room() { Id = 1 } };
            _roomBookingServiceMock = new Mock<IRoomBookingService>();
            _processor = new RoomBookingRequestProcessor(_roomBookingServiceMock.Object);
            _roomBookingServiceMock.Setup(x => x.GetAvailableRooms(_request.Date)).Returns(_availableRooms);

        }

        [Fact]
        public void Should_Return_Booking_Responce_with_Request_Values()
        {
            // Act
            RoomBookingResult result = _processor.BookRoom(_request);

            // Assert
            //Assert.NotNull(result);
            //Assert.Equal(request.FullName, result.FullName);
            //Assert.Equal(request.Email, result.Email);
            //Assert.Equal(request.Date, result.Date);

            result.ShouldNotBeNull();

            result.FullName.ShouldBe(_request.FullName);
            result.Email.ShouldBe(_request.Email);
            result.Date.ShouldBe(_request.Date);


        }

        [Fact]
        public void Should_Throw_Exception_For_Null_Request()
        {
            // Arrange
            RoomBookingRequest? nullRequest = null;
            // Act & Assert
            var exception = Should.Throw<ArgumentNullException>(() => _processor.BookRoom(nullRequest));
            exception.ParamName.ShouldBe("request");
        }
        [Fact]
        public void Should_Save_Room_Booking_Request()
        {
            RoomBooking? saveBooking = null;
            _roomBookingServiceMock.Setup(x => x.Save(It.IsAny<RoomBooking>()))
                .Callback<RoomBooking>(booking =>
                {
                    saveBooking = booking;
                });

            _processor.BookRoom(_request);
            _roomBookingServiceMock.Verify(x => x.Save(It.IsAny<RoomBooking>()), Times.Once);
            saveBooking.ShouldNotBeNull();
            saveBooking.FullName.ShouldBe(_request.FullName);
            saveBooking.Email.ShouldBe(_request.Email);
            saveBooking.Date.ShouldBe(_request.Date);
            saveBooking.RoomId.ShouldBe(_availableRooms.First().Id);
        }

        [Fact]
        public void Should_Not_Save_Room_Booking_Request_if_None_Avilable()
        {
            _availableRooms.Clear();
            _processor.BookRoom(_request);
            _roomBookingServiceMock.Verify(x => x.Save(It.IsAny<RoomBooking>()), Times.Never);

        }

        [Theory]
        [InlineData(BookingResultFlag.Success, true)]
        [InlineData(BookingResultFlag.Failure, false)]
        public void Should_Return_Succes_Flag_In_Request(BookingResultFlag bookingResultFlag, bool isAvailable)
        {
            if (!isAvailable)
            {
                _availableRooms.Clear();
            }

            var result = _processor.BookRoom(_request);
            result.ShouldNotBeNull();
            bookingResultFlag.ShouldBe(result.Flag);

        }
        [Theory]
        [InlineData(1, true)]
        [InlineData(null, false)]
        public void Should_Return_RoomBookingId_In_Result(int? roomBookingId, bool isAvailable)
        {
            if (!isAvailable)
            {
                _availableRooms.Clear();
            }
            else
            {
                _roomBookingServiceMock.Setup(x => x.Save(It.IsAny<RoomBooking>()))
                .Callback<RoomBooking>(booking =>
                {
                    if (roomBookingId.HasValue)
                    {
                        booking.Id = roomBookingId.Value;
                    }
                });

            }
            var result = _processor.BookRoom(_request);
            result.RoomBookingId.ShouldBe(roomBookingId);
        }
    }
}