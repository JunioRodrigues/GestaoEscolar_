using GestaoEscolarContext.DataLayer.IRepository;
using GestaoEscolarModelo.Models;
using GestaoEscolarWeb.Areas.Admin.Models.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolarWeb.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly IRepository<Curso> _cursoData;
        private readonly IRepository<Turma> _turmaData;
        private readonly IRepository<Professor> _professorData;
        private readonly IRepository<Aluno> _alunoData;

        public HomeController(IRepository<Curso> cursoData, IRepository<Turma> turmaData, IRepository<Professor> professorData, IRepository<Aluno> alunoData)
        {
            _cursoData = cursoData;
            _turmaData = turmaData;
            _professorData = professorData;
            _alunoData = alunoData;
        }
        public IActionResult Index()
        {
            var vm = new AdminDashBoardViewModel()
            {
                TotalCursos = _cursoData.Count,
                TotalTurmas=_turmaData.Count,
                TotalProfessores=_professorData.Count,
                TotalAlunos=_alunoData.Count
            };
            return View(vm);
        }
    }
}
