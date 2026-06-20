using System.Collections.Generic;
using UnityEngine;

public static class PerformanceCommentGenerator
{
    private static readonly string[] usernames =
    {
        "matiasCARP_21",
        "Gordo_Sonido",
        "nowhereman_",
        "sf_233q",
        "RxCABJ",
        "sofiagomes_2",
        "FielALaMisa",
        "hombre_vencido",
        "holyMoly23930",
        "agustinaC.A4"
    };

    public static List<CommentData> Generate(PerformanceResultData result, Sprite[] avatars)
    {
        List<CommentData> comments = new();

        // Pasamos el array de avatars a cada generador
        comments.Add(GenerateChaosComment(result, avatars));
        comments.Add(GeneratePerformanceComment(result, avatars));

        if (Random.value <= 0.15f)
        {
            comments.Add(GenerateFunnyComment(avatars));
        }
        else
        {
            comments.Add(GenerateMinigameComment(result, avatars));
        }

        return comments;
    }

    private static CommentData Create(string message, Sprite[] avatars)
    {
        return new CommentData
        {
            UserName = usernames[Random.Range(0, usernames.Length)],
            Comment = message,
            Likes = Random.Range(10, 99),
            Replies = Random.Range(0, 25),
            Avatar = GetRandomAvatar(avatars)
        };
    }

    private static Sprite GetRandomAvatar(Sprite[] avatars)
    {
        if (avatars == null || avatars.Length == 0)
        {
            return null;
        }

        return avatars[Random.Range(0, avatars.Length)];
    }

    private static CommentData GenerateChaosComment(PerformanceResultData result, Sprite[] avatars)
    {
        if (result.WasSuspended)
        {
            return Create("Desastre es poco. Devuelvan la plata!!", avatars);
        }

        if (result.FinalChaos <= 20)
        {
            return Create("Me encanto. Cuando tocan de vuelta??", avatars);
        }

        if (result.FinalChaos <= 50)
        {
            return Create("Mal sonido y mucho olor.. Eso si, muy barato", avatars);
        }

        if (result.FinalChaos <= 80)
        {
            return Create("Ni se les ocurra ir con chicos. Una basura!!", avatars);
        }

        return Create("Que se yo xd", avatars);
    }

    private static CommentData GeneratePerformanceComment(PerformanceResultData result, Sprite[] avatars)
    {
        float ratio = (float)result.ResolvedIncidents / Mathf.Max(1, result.TotalIncidents);

        if (ratio >= 0.9f)
        {
            return Create("Estuvo epicooooooooooo", avatars);
        }

        if (ratio >= 0.7f)
        {
            return Create("La gente que labura ahi diez puntos eh", avatars);
        }

        if (ratio >= 0.5f)
        {
            return Create("Muy mala experiencia me lleve. Uds q opinan?", avatars);
        }

        return Create("¿A quien contrataron para el backstage? ¿Al enemigo?", avatars);
    }

    private static CommentData GenerateMinigameComment(PerformanceResultData result, Sprite[] avatars)
    {
        if (result.FailedMinigames == 0)
        {
            return Create("Aguante River", avatars);
        }

        if (result.FailedMinigames <= 2)
        {
            return Create("Nada que un buen zapateo no arregle.", avatars);
        }

        return Create("Los pibes del staff estaban corriendo en círculos gritando, tremendo.", avatars);
    }

    private static CommentData GenerateFunnyComment(Sprite[] avatars)
    {
        string[] funny =
        {
            "El baterista todavía me debe $15000 pesos de la birra.",
            "Alguien se volvió a afanar un cono de tránsito del estacionamiento.",
            "Vi a un plomo tacklear a la máquina de café porque no le tiraba el cortado.",
            "Los baños químicos cobraron conciencia propia a mitad del pogo.",
            "Mi primo desaparecio en el pogo... lo encontre comiendo un pancho doble a la salida"
        };

        return Create(funny[Random.Range(0, funny.Length)], avatars);
    }
}