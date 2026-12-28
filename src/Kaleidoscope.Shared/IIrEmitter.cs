using Kaleidoscope.Shared.AST;
using LLVMSharp;

namespace Kaleidoscope.Shared;

public interface IIrEmitter
{
    void BeginBatch();
    void CommitBatch();
    void AbortBatch();
    LLVMValueRef Emit(Expression expr);
    LLVMModuleRef ExtractModuleAndReset(string moduleName);
}
