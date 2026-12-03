using System.Security.Claims;
using EPYO2.Data;
using EPYO2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EPYO2.Controllers
{
    [Authorize] // Exige que o usuário esteja logado
    public class TarefasController : Controller
    {
        private readonly AppDbContext _context;

        public TarefasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Tarefas
        public async Task<IActionResult> Index(int? grupoId, int? responsavelId, string? busca)
        {
            try
            {
                // Garante etiquetas iniciais no banco se ainda não houver nenhuma cadastrada
                if (!await _context.Etiquetas.AnyAsync())
                {
                    _context.Etiquetas.AddRange(
                        new Etiqueta { Titulo = "Desenvolvimento", Cor = "#0d6efd" },
                        new Etiqueta { Titulo = "Bug / Correção", Cor = "#dc3545" },
                        new Etiqueta { Titulo = "Design / UI", Cor = "#6f42c1" },
                        new Etiqueta { Titulo = "Documentação", Cor = "#198754" }
                    );
                    await _context.SaveChangesAsync();
                }

                // Monta a consulta com os relacionamentos
                var query = _context.Tarefas
                    .Include(t => t.Responsavel)
                    .Include(t => t.Grupo)
                    .Include(t => t.Etiqueta)
                    .AsQueryable();

                if (grupoId.HasValue)
                    query = query.Where(t => t.GrupoId == grupoId.Value);

                if (responsavelId.HasValue)
                    query = query.Where(t => t.ResponsavelId == responsavelId.Value);

                if (!string.IsNullOrWhiteSpace(busca))
                {
                    var termo = busca.Trim().ToLower();
                    query = query.Where(t =>
                        t.Titulo.ToLower().Contains(termo) ||
                        t.Descricao.ToLower().Contains(termo));
                }

                var tarefas = await query
                    .OrderByDescending(t => t.DataAbertura)
                    .ToListAsync();

                // Dados para os filtros e modais
                ViewBag.Pessoas = await _context.Pessoas.OrderBy(p => p.Nome).ToListAsync();
                ViewBag.Grupos = await _context.Grupos.Where(g => g.Status).OrderBy(g => g.TituloGrupo).ToListAsync();
                ViewBag.Etiquetas = await _context.Etiquetas.OrderBy(e => e.Titulo).ToListAsync();

                ViewBag.GrupoFiltro = grupoId;
                ViewBag.ResponsavelFiltro = responsavelId;
                ViewBag.BuscaFiltro = busca;

                return View(tarefas);
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao carregar tarefas: " + ex.Message;
                return View(new List<Tarefa>());
            }
        }

        // POST: /Tarefas/Criar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Criar(string titulo, string? descricao, string prioridade, string estagio, int? responsavelId, int? grupoId, int? etiquetaId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(titulo))
                {
                    TempData["Erro"] = "O título da tarefa é obrigatório.";
                    return RedirectToAction(nameof(Index));
                }

                var estagioValido = NormalizarEstagio(estagio);

                // Se nenhum responsável for escolhido, atribui ao usuário logado
                if (!responsavelId.HasValue)
                {
                    var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (int.TryParse(userIdStr, out int userId))
                        responsavelId = userId;
                }

                var novaTarefa = new Tarefa
                {
                    Titulo = titulo.Trim(),
                    Descricao = descricao?.Trim() ?? string.Empty,
                    Prioridade = string.IsNullOrWhiteSpace(prioridade) ? "Media" : prioridade,
                    Estagio = estagioValido,
                    Status = estagioValido == "Concluido",
                    DataAbertura = DateTime.Now,
                    DataFechamento = estagioValido == "Concluido" ? DateTime.Now : null,
                    ResponsavelId = responsavelId,
                    GrupoId = grupoId,
                    EtiquetaId = etiquetaId
                };

                _context.Tarefas.Add(novaTarefa);
                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Tarefa criada com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao criar tarefa: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Tarefas/Editar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int tarefaId, string titulo, string? descricao, string prioridade, string estagio, int? responsavelId, int? grupoId, int? etiquetaId)
        {
            try
            {
                var tarefa = await _context.Tarefas.FindAsync(tarefaId);
                if (tarefa == null)
                {
                    TempData["Erro"] = "Tarefa não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                if (string.IsNullOrWhiteSpace(titulo))
                {
                    TempData["Erro"] = "O título da tarefa é obrigatório.";
                    return RedirectToAction(nameof(Index));
                }

                var estagioValido = NormalizarEstagio(estagio);

                tarefa.Titulo = titulo.Trim();
                tarefa.Descricao = descricao?.Trim() ?? string.Empty;
                tarefa.Prioridade = string.IsNullOrWhiteSpace(prioridade) ? "Media" : prioridade;
                tarefa.Estagio = estagioValido;
                tarefa.Status = estagioValido == "Concluido";
                tarefa.DataFechamento = estagioValido == "Concluido"
                    ? (tarefa.DataFechamento ?? DateTime.Now)
                    : null;
                tarefa.ResponsavelId = responsavelId;
                tarefa.GrupoId = grupoId;
                tarefa.EtiquetaId = etiquetaId;

                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Tarefa atualizada com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao atualizar tarefa: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Tarefas/Mover (usado pelo Drag & Drop e pelos botões rápidos)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Mover([FromBody] MoverTarefaRequest request)
        {
            try
            {
                var tarefa = await _context.Tarefas.FindAsync(request.TarefaId);
                if (tarefa == null)
                    return NotFound(new { sucesso = false, mensagem = "Tarefa não encontrada." });

                var estagioValido = NormalizarEstagio(request.NovoEstagio);

                tarefa.Estagio = estagioValido;
                tarefa.Status = estagioValido == "Concluido";
                tarefa.DataFechamento = estagioValido == "Concluido" ? DateTime.Now : null;

                await _context.SaveChangesAsync();

                return Ok(new { sucesso = true, estagio = estagioValido });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { sucesso = false, mensagem = ex.Message });
            }
        }

        // POST: /Tarefas/Excluir
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int tarefaId)
        {
            try
            {
                var tarefa = await _context.Tarefas.FindAsync(tarefaId);
                if (tarefa == null)
                {
                    TempData["Erro"] = "Tarefa não encontrada.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Tarefas.Remove(tarefa);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Tarefa excluída com sucesso!";
            }
            catch (Exception ex)
            {
                TempData["Erro"] = "Erro ao excluir tarefa: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private static string NormalizarEstagio(string? estagio)
        {
            return estagio switch
            {
                "Em Andamento" => "Em Andamento",
                "Concluido" => "Concluido",
                _ => "A Fazer"
            };
        }

        public class MoverTarefaRequest
        {
            public int TarefaId { get; set; }
            public string NovoEstagio { get; set; } = "A Fazer";
        }
    }
}
