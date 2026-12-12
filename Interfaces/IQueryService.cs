
using Employee.API.DTOs.Queries;

namespace Employee.API.Interfaces
{
    public interface IQueryService
    {
        Task<QueryResponseDto> CreateQueryAsync(
            int userId,
            CreateQueryDto dto);

        Task<List<QueryResponseDto>> GetMyQueriesAsync(int userId);

        Task<List<QueryResponseDto>> GetAllQueriesAsync(int userId);

        Task<QueryResponseDto> GetQueryByIdAsync(
            int queryId,
            int userId);

        Task<QueryResponseDto> SendMessageAsync(
            int queryId,
            int userId,
            SendQueryMessageDto dto);

        Task<QueryResponseDto> UpdateStatusAsync(
            int queryId,
            int userId,
            UpdateQueryStatusDto dto);
    }
}
