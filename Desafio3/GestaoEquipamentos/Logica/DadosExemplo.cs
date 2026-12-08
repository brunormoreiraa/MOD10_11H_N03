using System.Collections.Generic;
using GestaoEquipamentos.Modelo;

namespace GestaoEquipamentos.Logica
{
    // Equipamentos para testar a aplicação sem ter de os escrever à mão
    public static class DadosExemplo
    {
        public static void Carregar(List<Equipamento> lista)
        {
            lista.Add(new Equipamento("HP", "ProDesk 400 G6", "CZC0193HP", "B12", 2020, 650));
            lista.Add(new Equipamento("Lenovo", "ThinkCentre M70q", "MJ0LEN2245", "B12", 2022, 720));
            lista.Add(new Equipamento("Dell", "OptiPlex 3060", "DL3060X19", "C04", 2019, 650));
            lista.Add(new Equipamento("Epson", "EcoTank ET-2850", "X5EP28501", "Secretaria", 2021, 280));
            lista.Add(new Equipamento("Brother", "HL-L2350DW", "BRL2350E8", "B10", 2019, 150));
            lista.Add(new Equipamento("Epson", "EB-W49", "EPW49X0219", "C04", 2019, 650));
        }
    }
}
