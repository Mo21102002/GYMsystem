using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMsystem.Bll.Common
{
    public record Resulte(bool success, string? error = null,ResulteKind Kind = ResulteKind.Ok)
    {
        public static Resulte Ok() => new (true);
        public static Resulte Fail(string message, ResulteKind kind = ResulteKind.Conflict) => new(false, message);
        public static Resulte NoFound(string message = "Not Fount") => new(false, message, ResulteKind.NotFound);
        public static Resulte Validation(string message = "Not Fount") => new(false, message, ResulteKind.ValidationFaild);
    }

    public record Resulte<T>(bool success, T? Value,string? error = null, ResulteKind Kind = ResulteKind.Ok)
    {
        public static Resulte<T> Ok(T Value) => new(true,Value);
        public static Resulte<T> Fail(string message,ResulteKind kind = ResulteKind.Conflict) => new(false,default, message);
        public static Resulte<T> NoFound(string message = "Not Fount") => new(false,default ,message, ResulteKind.NotFound);
        public static Resulte<T> Validation(string message = "Not Fount") => new(false, default,message, ResulteKind.ValidationFaild);
    }
}
