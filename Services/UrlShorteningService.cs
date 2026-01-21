using Microsoft.EntityFrameworkCore;
using ShortenerUrlAPI.Data;
using ShortenerUrlAPI.Helpers;

namespace ShortenerUrlAPI.Services
{
    public class UrlShorteningService
    {
        private readonly Random _random = new Random();
        private readonly AppDbContext _context;

        public UrlShorteningService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateCodeAsync()
        {
            while (true)
            {
                var code = GenerateCode(ShortLinkSettings.Length, ShortLinkSettings.Alphabet);
                if (!await IsUniqueCode(code))
                {
                    return code;
                }
            }
        }

        private string GenerateCode(int length, string alphabet)
        {
            var arrayCode = new char[length];
            int alphabetLength = alphabet.Length;

            for (int i = 0; i < length; i++)
            {
                var index = _random.Next(alphabetLength);
                arrayCode[i] = alphabet[index];
            }

            return new string(arrayCode);
        }

        private async Task<bool> IsUniqueCode(string code)
        {
            return await _context.ShortenedUrls.AnyAsync(su => su.Code == code);
        }
    }
}