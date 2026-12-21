using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;

// Supabase에 바로 접속해 테이블을 읽는 정적 클래스
public static class SupabaseApi
{
    // 내 Supabase 프로젝트의 주소와 공개 키
    private const string BaseUrl = "https://[PROJECT-REF].supabase.co";
    private const string PublishableKey = "[PUBLISHABLE-KEY]";

    // 테이블의 모든 행을 받는다. T는 테이블의 한 행과 짝지은 클래스
    public static async UniTask<List<T>> GetAllAsync<T>() where T : BaseModel, new()
    {
        // 주소와 공개 키로 접속한다
        Client client = new Client(BaseUrl, PublishableKey);
        await client.InitializeAsync();

        // T와 짝지은 테이블에서 모든 행을 받는다
        var response = await client.From<T>().Get();
        return response.Models;
    }
}
