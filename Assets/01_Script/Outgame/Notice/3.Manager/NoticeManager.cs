using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

// Supabase의 notices 테이블에서 공지를 받아 화면에 넘기는 싱글톤 클래스.
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    // 공지를 번호 순서로 돌려준다. 받지 못하면 null을 돌려준다.
    public async UniTask<IReadOnlyList<Notice>> LoadNoticesAsync()
    {
        try
        {
            // 테이블의 모든 행을 받는다.
            List<NoticeDTO> rows = await SupabaseApi.GetAllAsync<NoticeDTO>();

            // 행을 공지로 바꾼다. 테이블은 행의 순서를 약속하지 않으므로 번호로 줄을 세운다.
            return rows
                .OrderBy(row => row.Id)
                .Select(row => new Notice(row.Id, row.Type, row.Title, row.Description))
                .ToList();
        }
        catch (Exception exception)
        {
            // 연결 끊김, 권한 없음, 잘못된 응답은 모두 공지를 받지 못한 것으로 본다.
            Debug.LogWarning($"공지를 받지 못했습니다: {exception.Message}");
            return null;
        }
    }
}
