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
	/// CSMContextProviderData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface ICSMContextProviderData :
		IContextProviderData
	{
		/// <remarks>
		/// TargetTransform: 'LinearTransform' in DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in DAI.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in DAI.<br/>
		/// </remarks>
		ILinearTransform TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 2 in DAI.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputList: 'SpatialEntityList' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialEntityList? InputList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartnerInputList: 'SpatialEntityList' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialEntityList? PartnerInputList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CasterInputList: 'SpatialEntityList' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ISpatialEntityList? CasterInputList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
