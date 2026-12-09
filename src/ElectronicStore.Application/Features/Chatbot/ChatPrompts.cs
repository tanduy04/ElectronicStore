using System.Globalization;
using System.Text;
using ElectronicStore.Application.Abstractions.Chat;

namespace ElectronicStore.Application.Features.Chatbot;

/// <summary>The prompts sent to the model, and the fixed replies used when it cannot help.</summary>
internal static class ChatPrompts
{
    public const string Greeting = "Xin chào! Tôi có thể giúp gì cho bạn?";
    public const string NotUnderstood = "Xin lỗi, tôi không thể phân tích câu hỏi của bạn.";
    public const string CannotAnswer = "Xin lỗi, tôi không thể tạo câu trả lời lúc này.";
    public const string NoProducts = "Xin lỗi, tôi không tìm thấy sản phẩm phù hợp với yêu cầu của bạn.";

    private static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

    public static string FoundProducts(int count) => $"Mình tìm thấy {count} sản phẩm phù hợp cho bạn.";

    /// <summary>Asks the model to turn the question into a <see cref="ChatIntent"/> JSON object.</summary>
    public static string Intent(ChatCatalog catalog, IEnumerable<ChatMessage> history, string question)
    {
        var prompt = new StringBuilder("""
            Bạn là trợ lý ảo của cửa hàng Điện máy xanh.

            NHIỆM VỤ: Phân tích câu hỏi của người dùng và TRẢ VỀ CHỈ MỘT JSON hợp lệ theo schema sau:

            {
              "isProductQuery": true/false,
              "keywords": [/* các từ khóa tìm kiếm */],
              "minPrice": /* số hoặc null */,
              "maxPrice": /* số hoặc null */,
              "cheapest": true/false,
              "mostExpensive": true/false,
              "categoryIds": [/* mảng ID danh mục */],
              "brandIds": [/* mảng ID thương hiệu */],
              "limit": /* số lượng sản phẩm 1-10 */,
              "message": "/* nếu isProductQuery=false, đây là câu trả lời trực tiếp cho người dùng (nếu liên quan đến bảo mật thì mời liên hệ 1900 1068 để gặp nhân viên hỗ trợ) */"
            }

            HƯỚNG DẪN:
            - Nếu người dùng KHÔNG hỏi về sản phẩm (chào hỏi, thông tin cửa hàng, chính sách...) → isProductQuery=false và viết câu trả lời vào "message"
            - Nếu người dùng HỎI VỀ SẢN PHẨM → isProductQuery=true và điền các trường lọc phù hợp
            - Dùng danh sách THƯƠNG HIỆU và DANH MỤC dưới đây để đổi tên thành ID
            - KHÔNG in thêm gì ngoài JSON

            """);

        prompt.AppendLine("DANH SÁCH THƯƠNG HIỆU (BRANDS):");
        foreach (var brand in catalog.Brands)
            prompt.AppendLine($"- ID: {brand.Id}, Tên: {brand.Name}");

        prompt.AppendLine().AppendLine("DANH SÁCH DANH MỤC (CATEGORIES):");
        foreach (var category in catalog.Categories)
            prompt.AppendLine($"- ID: {category.Id}, Tên: {category.Name}");

        if (catalog.Faq.Count > 0)
        {
            prompt.AppendLine().AppendLine("HỎI ĐÁP CỦA CỬA HÀNG:");
            foreach (var faq in catalog.Faq)
                prompt.AppendLine($"- Câu hỏi: {faq.Question}, Câu trả lời: {faq.Answer}");
        }

        AppendHistory(prompt, history);

        return prompt.AppendLine().AppendLine("CÂU HỎI HIỆN TẠI:").AppendLine(question).ToString();
    }

    /// <summary>Asks for a short sales pitch about the products found.</summary>
    public static string ProductReply(IEnumerable<ChatMessage> history, string question, IReadOnlyList<ChatProduct> products)
    {
        var prompt = new StringBuilder("Bạn là trợ lý bán hàng thân thiện của cửa hàng Điện máy xanh.").AppendLine();
        AppendHistory(prompt, history);

        prompt.AppendLine().AppendLine($"Câu hỏi của khách hàng: {question}");
        prompt.AppendLine().AppendLine("Danh sách sản phẩm tìm được:");
        foreach (var product in products)
            prompt.AppendLine($"- {product.Name}: {product.Price.ToString("N0", Vietnamese)} VNĐ");

        return prompt
            .AppendLine()
            .AppendLine("YÊU CẦU: Viết 1-2 câu giới thiệu ngắn gọn, thân thiện bằng tiếng Việt. CHỈ TRẢ VĂN BẢN, KHÔNG JSON.")
            .ToString();
    }

    /// <summary>Asks for an answer grounded in the knowledge base entries found.</summary>
    public static string FaqAnswer(string question, IReadOnlyList<KnowledgeMatch> contexts)
    {
        var prompt = new StringBuilder("""
            Bạn là một trợ lý AI thông minh. Dựa trên các thông tin context bên dưới, hãy trả lời câu hỏi của người dùng một cách chính xác và tự nhiên.

            CÁC CONTEXT LIÊN QUAN:
            """).AppendLine();

        for (var i = 0; i < contexts.Count; i++)
            prompt.AppendLine($"Context {i + 1} (Score: {contexts[i].Score:F4}):")
                .AppendLine($"Q: {contexts[i].Question}")
                .AppendLine($"A: {contexts[i].Answer}")
                .AppendLine();

        return prompt.AppendLine($"""
            CÂU HỎI CỦA NGƯỜI DÙNG:
            {question}

            HƯỚNG DẪN:
            - Sử dụng thông tin từ context để trả lời
            - Nếu context không đủ thông tin, hãy nói rõ điều đó
            - Trả lời ngắn gọn, rõ ràng bằng tiếng Việt
            - Không bịa đặt thông tin không có trong context

            TRẢ LỜI:
            """).ToString();
    }

    private static void AppendHistory(StringBuilder prompt, IEnumerable<ChatMessage> history)
    {
        var lines = history.Select(m => $"{m.Role}: {m.Content}").ToList();
        if (lines.Count == 0)
            return;

        prompt.AppendLine().AppendLine("LỊCH SỬ CUỘC TRÒ CHUYỆN:");
        lines.ForEach(line => prompt.AppendLine(line));
    }
}
