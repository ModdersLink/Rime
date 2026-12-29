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
	/// VoiceOverLabelArray, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IVoiceOverLabelArray :
		IDataContainer
	{
		/// <remarks>
		/// Name: 'CString' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: LayoutImmutable in Beyond, Casablanca, Excalibur, Incom, Kingston, PVZGW3, Roboto, Walrus, none in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: "" in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LabelValues: 'VoiceOverLabelValue[]' in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, Glacier, Incom, Kingston, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IList<IVoiceOverLabelValue?> LabelValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
