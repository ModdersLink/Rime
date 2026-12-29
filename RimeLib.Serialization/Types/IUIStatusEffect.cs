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
	/// UIStatusEffect, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIStatusEffect :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Color: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxStacks: 'IntegerProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IIntegerProvider? MaxStacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'TextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureAsset? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDuration: 'FloatProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatProvider? MaxDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string DebugName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatusEffectId: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		int StatusEffectId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeDeltaType: 'TimeDeltaType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		TimeDeltaType TimeDeltaType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDetonator: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsDetonator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPrimer: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsPrimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDurationInfinite: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IsDurationInfinite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
