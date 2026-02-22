using MediatR;
using HostelManagementSystem.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace HostelManagementSystem.Application.Students;

public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, bool>
{
    private readonly IStudentRepository _studentRepo;

    public DeleteStudentHandler(IStudentRepository studentRepo)
    {
        _studentRepo = studentRepo;
    }

    public async Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        var student = await _studentRepo.GetByIdAsync(request.Id);
        if (student == null) return false;

        await _studentRepo.DeleteAsync(student);
        await _studentRepo.SaveChangesAsync();

        return true;
    }
}
