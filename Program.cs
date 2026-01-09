using GerenciadorDeSemaforos.Entities;
using GerenciadorDeSemaforos.Services;

var semaforosLista = new List<Semaforo>
{
    new Semaforo(1, CorEnum.Vermelho),
    new Semaforo(2, CorEnum.Vermelho),
    new Semaforo(3, CorEnum.Verde)
};

OrquestradorService orquestrador = new OrquestradorService(semaforosLista);
orquestrador.GerenciarSemaforos();