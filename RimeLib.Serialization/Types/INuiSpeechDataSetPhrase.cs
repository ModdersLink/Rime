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
	/// NuiSpeechDataSetPhrase, declared in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface INuiSpeechDataSetPhrase :
		INuiSpeechPhrase
	{
		/// <remarks>
		/// Param: 'CString' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: "" in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		string Param
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataType: 'NuiSpeechTargetDataType' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		NuiSpeechTargetDataType DataType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceUpdate: 'Boolean' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// Default: false in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw.<br/>
		/// </remarks>
		bool ForceUpdate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSource: 'UISimpleDataSource' in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// Default: { DataCategory: null, DataKey: 0 } in Havana, PVZGW1, PVZGW2, Warsaw.<br/>
		/// </remarks>
		IUISimpleDataSource DataSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
