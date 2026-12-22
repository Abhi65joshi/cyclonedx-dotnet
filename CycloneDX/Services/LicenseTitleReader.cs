// This file is part of CycloneDX Tool for .NET
//
// Licensed under the Apache License, Version 2.0 (the “License”);
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an “AS IS” BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// SPDX-License-Identifier: Apache-2.0
// Copyright (c) OWASP Foundation. All Rights Reserved.

using System;
using System.IO;
using System.Linq;

namespace CycloneDX.Services
{
    /// <summary>
    /// Finds the title of a license document, e.g. "Vendor Commercial Software License".
    /// </summary>
    internal static class LicenseTitleReader
    {
        private const int MaxTitleLength = 100;

        // A first line starting with one of these is legal text, not a title.
        private static readonly string[] _legalTextPrefixes =
        {
            "Copyright",
            "(c)",
            "\u00A9",
            "All rights reserved",
            "Permission is",
        };

        /// <summary>
        /// Returns the first non-empty line if it looks like a title, otherwise null.
        /// </summary>
        public static string GetTitle(byte[] content, bool isMarkdown)
        {
            // StreamReader detects and removes a byte order mark.
            using var reader = new StreamReader(new MemoryStream(content));

            string line;
            do
            {
                line = reader.ReadLine();
                if (line == null)
                {
                    return null;
                }
                line = line.Trim();
            }
            while (line.Length == 0);

            if (isMarkdown)
            {
                // "# My License" and "**My License**" both become "My License"
                line = line.Trim('#', '*', ' ');
            }

            return LooksLikeTitle(line) ? line : null;
        }

        private static bool LooksLikeTitle(string line)
        {
            return line.Length <= MaxTitleLength
                && line.Any(char.IsLetter)
                // Control and replacement characters mean this is not readable text.
                && !line.Any(c => char.IsControl(c) || c == '\uFFFD')
                // A trailing period means a sentence.
                && !line.EndsWith('.')
                && !_legalTextPrefixes.Any(p => line.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        }
    }
}
