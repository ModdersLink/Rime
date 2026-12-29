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
	/// GraniteLayoutMetadataItem, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IGraniteLayoutMetadataItem
	{
		/// <remarks>
		/// GenericData: 'GraniteGenericMetadata' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Weight: { SettingReference: { Item: null }, FallbackValue: 1.0 }, IsKillSwitched: { SettingReference: { Item: null }, FallbackValue: false }, ItemId: { Item: null }, Tags: null, DebugName: "", NameSid: "" } in Glacier.<br/>
		/// </remarks>
		IGraniteGenericMetadata GenericData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Layout: 'SpatialGemLayoutAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISpatialGemLayoutAsset? Layout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// POIIdentifier: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint POIIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
