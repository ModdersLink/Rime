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
	/// PamRVNavObjectContainerAsset, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamRVNavObjectContainerAsset :
		IAsset
	{
		/// <remarks>
		/// ActiveRunnersVisionObjects: 'PamRVNavObject[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamRVNavObject?> ActiveRunnersVisionObjects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
