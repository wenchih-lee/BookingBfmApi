namespace BookingBfmApi.DTOs
{
    public class BookingModels
    {
        // 主請求物件
        public class BookingRequest
        {
            public List<AirInfo> AirInfos { get; set; } // 航段資料 [cite: 2541]
            public CrtInfo CrtInfo { get; set; }        // 訂位者資訊 [cite: 2541]
            public List<PaxInfo> PaxInfos { get; set; } // 旅客資訊 
        }

        // 1. 航班資訊 (來自 BFM 查到的結果)
        public class AirInfo
        {
            public string DepDate { get; set; }         // 出發日期 (yyyy-MM-dd) [cite: 2541]
            public string AirLineCode { get; set; }     // 航空公司 (如 CI) [cite: 2541]
            public string FlightNumber { get; set; }    // 班號 (如 100) [cite: 2541]
            public string DepartureAirport { get; set; } // 出發機場 (如 TPE) [cite: 2541]
            public string ArrivalAirport { get; set; }   // 抵達機場 (如 NRT) [cite: 2541]
            public string Rbd { get; set; }             // 訂位艙等 (如 Y, Q) [cite: 2541]
        }

        // 2. 訂位聯絡人 (Agent) 資訊
        public class CrtInfo
        {
            public string ReceiveFrom { get; set; }     // 簽收人 (通常填 API 或公司名) [cite: 2541]
            public string AgentPhone { get; set; }      // 旅行社電話 [cite: 2541]
            public string AgentName { get; set; }       // 旅行社名稱 
            public List<string> Remarks { get; set; }   // 備註 
        }

        // 3. 旅客資訊
        public class PaxInfo
        {
            public string FirstName { get; set; }       // 名 (英文) 
            public string LastName { get; set; }        // 姓 (英文) 
            public int Title { get; set; }              // 稱謂: 0:MR, 1:MS, 2:MISS, 3:MSTR, 4:MRS 
            public string PaxType { get; set; }         // 旅客類型: ADT (成人), CHD (小孩) [cite: 2553]
            public List<string> Mobiles { get; set; }   // 旅客手機 
            public List<string> Emails { get; set; }    // 旅客 Email 
        }

        // 回傳結果 (Response)
        public class BookingResponse
        {
            public string Message { get; set; }         // 錯誤訊息 (null 代表成功) [cite: 2561]
            public string PnrCode { get; set; }         // 訂位代號 [cite: 2561]
            public List<string> WarningMsgs { get; set; } // 警告訊息 [cite: 2561]
        }
    }
}
