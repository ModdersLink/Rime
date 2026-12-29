///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// RootContext, declared in Beyond, Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface IRootContext :
		IContextBase
	{
		/// <remarks>
		/// Contexts: 'AppendableContext[]' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IList<IAppendableContext?> Contexts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'ContextKey' in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { ConstOpaqueKey: 0 } in Beyond, Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		IContextKey Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
