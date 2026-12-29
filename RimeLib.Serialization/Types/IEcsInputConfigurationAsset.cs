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
	/// EcsInputConfigurationAsset, declared in Beyond, Excalibur, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Morrison.<br/>
	/// </remarks>
	public interface IEcsInputConfigurationAsset :
		IInputConfigurationAsset
	{
		/// <remarks>
		/// InputLayerMap: 'InputLayerMapping[]' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IList<IInputLayerMapping> InputLayerMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
