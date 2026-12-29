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
	/// EATVariable, declared in Beyond, Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IEATVariable :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// VariableDescription: 'CString' in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: LayoutImmutable in Beyond, none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string VariableDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableType: 'EATVariableType' in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		EATVariableType VariableType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
