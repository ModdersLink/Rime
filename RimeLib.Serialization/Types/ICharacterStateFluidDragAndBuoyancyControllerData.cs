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
	/// CharacterStateFluidDragAndBuoyancyControllerData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface ICharacterStateFluidDragAndBuoyancyControllerData :
		ICharacterStateBaseControllerData
	{
		/// <summary>
		/// The type of CharacterStateFluidDragAndBuoyancyControllerData.DistanceFromFluidSurface, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union DistanceFromFluidSurfaceUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateFluidDragAndBuoyancyControllerData.FluidSurfaceSpeed, which differs between games.
		/// </summary>
		/// <remarks>
		/// IFloatChannelData?: 'FloatChannelData' from Casablanca.<br/>
		/// IPublicFloatChannelRef: 'PublicFloatChannelRef' from Kingston.<br/>
		/// </remarks>
		public union FluidSurfaceSpeedUnion(IFloatChannelData?, IPublicFloatChannelRef);

		/// <summary>
		/// The type of CharacterStateFluidDragAndBuoyancyControllerData.EnabledChannels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBoolChannelData?&gt;: 'BoolChannelData[]' from Casablanca.<br/>
		/// IList&lt;IPublicBoolChannelRef&gt;: 'PublicBoolChannelRef[]' from Kingston.<br/>
		/// </remarks>
		public union EnabledChannelsUnion(IList<IBoolChannelData?>, IList<IPublicBoolChannelRef>);

		/// <summary>
		/// The type of CharacterStateFluidDragAndBuoyancyControllerData.Acceleration, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union AccelerationUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <summary>
		/// The type of CharacterStateFluidDragAndBuoyancyControllerData.Velocity, which differs between games.
		/// </summary>
		/// <remarks>
		/// IVec3ChannelData?: 'Vec3ChannelData' from Casablanca.<br/>
		/// IPublicVec3ChannelRef: 'PublicVec3ChannelRef' from Kingston.<br/>
		/// </remarks>
		public union VelocityUnion(IVec3ChannelData?, IPublicVec3ChannelRef);

		/// <remarks>
		/// DistanceFromFluidSurface: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		DistanceFromFluidSurfaceUnion DistanceFromFluidSurface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FluidSurfaceSpeed: 'FloatChannelData' in Casablanca, 'PublicFloatChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		FluidSurfaceSpeedUnion FluidSurfaceSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledChannels: 'BoolChannelData[]' in Casablanca, 'PublicBoolChannelRef[]' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		EnabledChannelsUnion EnabledChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Acceleration: 'Vec3ChannelData' in Casablanca, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		AccelerationUnion Acceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Velocity: 'Vec3ChannelData' in Casablanca, 'PublicVec3ChannelRef' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		VelocityUnion Velocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuoyancyCoefficient: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 40.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float BuoyancyCoefficient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DragCoefficientLinear: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 30.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DragCoefficientLinear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DragCoefficientQuadratic: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 5.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DragCoefficientQuadratic
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GravityCoefficient: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: -30.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float GravityCoefficient
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectHeight: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.3 in Casablanca, Kingston.<br/>
		/// </remarks>
		float ObjectHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetOffset: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float TargetOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetOffsetVariance: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 0.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float TargetOffsetVariance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetOffsetVarianceFrequency: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 3.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float TargetOffsetVarianceFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntController: 'AntRef' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca.<br/>
		/// </remarks>
		new IAntRef AntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceDistanceRequiredHorizontalDrag: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float SurfaceDistanceRequiredHorizontalDrag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
