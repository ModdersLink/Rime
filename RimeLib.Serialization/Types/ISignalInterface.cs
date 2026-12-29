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
	/// SignalInterface, declared in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface ISignalInterface :
		IAsset
	{
		/// <remarks>
		/// SignalNames: 'CString[]' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<string> SignalNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalProperties: 'ViewPropertyDefinition[]' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IViewPropertyDefinition> SignalProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
