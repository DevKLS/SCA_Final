namespace SCA.Application.DTOs;
public static class Catalogo
{
    private static string[] P(params string[] p) => p;
    private static Campo F(string k,string l,string t="text",bool r=true,params string[] o) => new(k,l,t,r,o.Length==0?null:o);
    private static Acao A(string c,string t,string[] p,params Campo[] f)=>new(c,t,p,f);
    private static Campo Id(string k="id",string l="ID")=>F(k,l,"number");
    private static Campo[] Aluno => [F("codigo","Matrícula acadêmica"),F("nome","Nome"),F("cpf","CPF"),F("email","E-mail","email",false),F("telefone","Telefone","text",false),F("endereco","Endereço","text",false)];
    private static Campo[] Professor => [F("codigo","Matrícula funcional"),F("nome","Nome"),F("titulacao","Titulação"),F("contrato","Forma de contratação"),F("email","E-mail","email",false),F("telefone","Telefone","text",false),F("endereco","Endereço","text",false),F("curriculo","Currículo resumido","text",false)];
    private static Campo[] Disciplina => [F("codigo","Código"),F("nome","Nome"),F("creditos","Créditos","number"),F("carga","Carga horária","number"),F("descricao","Descrição","text",false)];
    private static Campo Dia => F("dia","Dia da semana","select",true,"Monday","Tuesday","Wednesday","Thursday","Friday","Saturday","Sunday");
    private static Campo[] Turma => [F("codigo","Código"),F("nome","Nome"),Id("disciplina","ID da disciplina"),Id("professor","ID do professor"),Id("periodo","ID do período"),Dia,F("inicio","Início","time"),F("fim","Fim","time"),F("local","Local"),F("capacidade","Capacidade","number")];
    public static readonly Modulo[] Modulos =
    [
        new("alunos","Alunos",P("DRA"),[
            A("criar","Cadastrar aluno",P("DRA"),Aluno),
            A("alterar","Alterar aluno",P("DRA"),[Id(),..Aluno]),
            A("excluir","Excluir logicamente",P("DRA"),Id())]),
        new("professores","Professores",P("DRH","Coordenacao"),[
            A("criar","Cadastrar professor",P("DRH"),Professor),
            A("alterar","Alterar professor",P("DRH"),[Id(),..Professor]),
            A("excluir","Excluir logicamente",P("DRH"),Id()),
            A("afastamento","Registrar afastamento",P("DRH"),Id("professor","ID do professor"),F("inicio","Início","date"),F("fim","Fim","date"),F("motivo","Motivo")),
            A("habilitar","Habilitar disciplina",P("Coordenacao"),Id("professor","ID do professor"),Id("disciplina","ID da disciplina"))]),
        new("disciplinas","Disciplinas / grade",P("DRA","Coordenacao","Aluno","Professor"),[
            A("criar","Cadastrar disciplina",P("DRA"),Disciplina),
            A("alterar","Alterar disciplina",P("DRA"),[Id(),..Disciplina]),
            A("excluir","Excluir logicamente",P("DRA"),Id()),
            A("requisito","Vincular pré-requisito",P("DRA"),Id("disciplina","ID da disciplina"),Id("requisito","ID da disciplina obrigatória"))]),
        new("periodos","Períodos e prazos",P("Coordenacao","DRA","Professor"),[
            A("criar","Cadastrar período",P("Coordenacao"),F("codigo","Código"),F("nome","Nome"),F("inicio","Data inicial","date"),F("fim","Data final","date")),
            A("abrir","Abrir período",P("Coordenacao"),Id()),
            A("encerrar","Encerrar período",P("Coordenacao"),Id()),
            A("cancelar","Cancelar período",P("Coordenacao"),Id()),
            A("prazo","Definir prazo",P("Coordenacao"),Id("periodo","ID do período"),F("tipo","Tipo","select",true,"Avaliacao","Frequencia"),F("limite","Data e hora limite","datetime-local"))]),
        new("disponibilidade","Disponibilidade docente",P("Coordenacao","Professor"),[
            A("criar","Informar disponibilidade",P("Professor","Coordenacao"),F("professor","ID professor (coordenação)","number",false),Dia,F("inicio","Início","time"),F("fim","Fim","time"))]),
        new("turmas","Turmas",P("DRA","Coordenacao","Aluno","Professor"),[
            A("criar","Criar turma e alocar professor",P("Coordenacao"),Turma),
            A("alterar","Alterar turma não confirmada",P("Coordenacao"),[Id(),..Turma]),
            A("confirmar","Confirmar turma",P("Coordenacao"),Id()),
            A("encerrar","Encerrar turma",P("Coordenacao"),Id()),
            A("excluir","Excluir turma não aberta",P("Coordenacao"),Id())]),
        new("matriculas","Inscrições e pauta",P("Aluno","DRA","Coordenacao","Professor"),[
            A("criar","Inscrever aluno",P("Aluno","DRA"),F("aluno","ID aluno (DRA)","number",false),Id("turma","ID da turma")),
            A("cancelar","Cancelar inscrição",P("Aluno","DRA"),Id()),
            A("nota","Lançar nota",P("Professor"),Id("matricula","ID da inscrição"),F("tipo","Avaliação","select",true,"P1","P2","P3"),F("nota","Nota de 0 a 10","number")),
            A("frequencia","Lançar frequência acumulada",P("Professor"),Id("matricula","ID da inscrição"),F("total","Total de aulas","number"),F("presentes","Aulas presentes","number")),
            A("finalizar","Concluir resultado acadêmico",P("Professor"),Id("matricula","ID da inscrição"))]),
        new("historicos","Histórico escolar",P("Aluno","DRA"),[
            A("solicitar","Solicitar histórico",P("Aluno","DRA"),F("aluno","ID aluno (DRA)","number",false)),
            A("emitir","Marcar histórico como emitido",P("DRA"),Id())]),
        new("auditoria","Auditoria",P("Admin"),[])
    ];
    public static Modulo Obter(string codigo,Acesso acesso)
    {
        var m=Modulos.SingleOrDefault(x=>x.Codigo==codigo)??throw new KeyNotFoundException("Módulo inexistente.");
        acesso.Exigir(m.Perfis); return m;
    }
}
