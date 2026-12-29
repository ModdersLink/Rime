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
	/// EARainDynamicState, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEARainDynamicState
	{
		/// <summary>
		/// The type of EARainDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from FC25, FC26.<br/>
		/// ushort: 'UInt16' from Madden25, Madden26.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(byte, ushort);

		/// <remarks>
		/// Params1: 'RainStaticParams' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { Color: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, FovScale: { x: 0.0, y: 0.0, z: 0.0 }, ScaleParams: { x: 0.0, y: 0.0, z: 0.0 }, Size: { x: 0.0, y: 0.0 }, Speed: { x: 0.0, y: 0.0 }, Turbulence: 0.0, MinSize: 0.0, ScaleY: false, ScaleX: false } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IRainStaticParams Params1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Params0: 'RainStaticParams' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Madden25, Madden26.<br/>
		/// Default: { Color: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, FovScale: { x: 0.0, y: 0.0, z: 0.0 }, ScaleParams: { x: 0.0, y: 0.0, z: 0.0 }, Size: { x: 0.0, y: 0.0 }, Speed: { x: 0.0, y: 0.0 }, Turbulence: 0.0, MinSize: 0.0, ScaleY: false, ScaleX: false } in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IRainStaticParams Params0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightMapHandle: 'Int32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		int HeightMapHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentTime: 'Float32' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0.0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		float CurrentTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in FC25, FC26, 'UInt16' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightMapUsage: 'UInt8' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		byte HeightMapUsage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindPower: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float WindPower
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindDirection: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float WindDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrecipitationLevel: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float PrecipitationLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeatherType: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float WeatherType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
