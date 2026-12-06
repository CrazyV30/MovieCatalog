using AutoMapper;
using backEnd.Contracts;
using backEnd.Contracts.Comment;
using backEnd.Contracts.Movie;
using backEnd.Contracts.Session;
using backEnd.Contracts.User;
using Bll.DTOs;
using BLL.DTOs;

namespace backEnd.MapperProfile
{
    public class ContractProfile:Profile
    {
        public ContractProfile()
        {
            //User
            CreateMap<UserDTO, UserResponse>().ReverseMap();
            CreateMap<UserDTO, UpdateMovieRequest>().ReverseMap();
            CreateMap<IdentityRegisterRequest, UserRegisterDTO>().ReverseMap();
            CreateMap<IdentityLoginRequest, UserLoginDTO>().ReverseMap();
            CreateMap<ChangePasswordRequest, ChangePasswordDto>();
            CreateMap<LoginResponse, LoginResponceDto>().ReverseMap();
            //Movie
            CreateMap<MovieDTO, MovieResponse>().ReverseMap();
            CreateMap<MovieDTO, CreateMovieRequest>().ReverseMap();
            CreateMap<MovieDTO, UpdateMovieRequest>().ReverseMap();
            //Comment
            CreateMap<CommentDTO, CommentResponse>().ReverseMap();
            CreateMap<CommentDTO, CommentRequest>().ReverseMap();
            //Filter
            CreateMap<SearchFilterContract, SearchFilterDTO>().ReverseMap();
            //Session
            CreateMap<SessionDTO, SessionResponse>().ForMember(dest => dest.MovieTitle, opt => opt.MapFrom(src => src.Movie.Title));
            CreateMap<SessionDTO, SessionRequest>().ReverseMap();

        }
    }
}
