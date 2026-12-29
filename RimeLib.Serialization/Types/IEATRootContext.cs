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
	/// EATRootContext, declared in Beyond, Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IEATRootContext :
		IRootContext
	{
		/// <remarks>
		/// DeltaTime: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		float DeltaTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EATVarStorage: 'EATVariableTableStorage' in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Beyond, none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IEATVariableTableStorage EATVarStorage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
