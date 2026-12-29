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
	/// ModBuilderTranspileNameErrorPayload, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IModBuilderTranspileNameErrorPayload :
		IModBuilderErrorPayloadBase
	{
		/// <remarks>
		/// errorInfo: 'ModBuilderTranspileNameErrorInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { TranspileName: "", TranspileType: 0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IModBuilderTranspileNameErrorInfo errorInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
