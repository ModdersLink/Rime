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
	/// FeatureDefinitionData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IFeatureDefinitionData :
		ILinkedSchematicChannelEntityData
	{
		/// <remarks>
		/// Dependencies: 'GameFeatureAsset[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameFeatureAsset?> Dependencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsShippingFeature: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: true in Roboto.<br/>
		/// </remarks>
		bool IsShippingFeature
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
