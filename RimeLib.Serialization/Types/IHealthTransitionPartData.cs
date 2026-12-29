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
	/// HealthTransitionPartData, declared in Incom, PVZGW3, Roboto, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IHealthTransitionPartData :
		IEntityData
	{
		/// <remarks>
		/// Health: 'UInt32' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Default: 100 in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint Health
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Part: 'PartData' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IPartData? Part
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthTransitions: 'HealthTransitionData[]' in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// Flags: none in Incom, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		IList<IHealthTransitionData?> HealthTransitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicBodyUpdateInfo: 'DynamicBodyUpdateInfo' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// Default: { PartStateMoments: null, BodyIndex: -1 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IDynamicBodyUpdateInfo DynamicBodyUpdateInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadiosityMaterialData: 'PartRadiosityMaterialData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IPartRadiosityMaterialData> RadiosityMaterialData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
