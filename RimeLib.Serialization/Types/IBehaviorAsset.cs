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
	/// BehaviorAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IBehaviorAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of BehaviorAsset.SoundSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x226d2db5?: '_type_0x226d2db5' from Dingo.<br/>
		/// I_type_0x5b8cc431?: '_type_0x5b8cc431' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union SoundSourceUnion(I_type_0x226d2db5?, I_type_0x5b8cc431?);

		/// <summary>
		/// The type of BehaviorAsset.FallbackTransformSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x9cca4165?: '_type_0x9cca4165' from Dingo.<br/>
		/// I_type_0x8b8246d4?: '_type_0x8b8246d4' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union FallbackTransformSourceUnion(I_type_0x9cca4165?, I_type_0x8b8246d4?);

		/// <summary>
		/// The type of BehaviorAsset.TransformSource, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x9cca4165?: '_type_0x9cca4165' from Dingo.<br/>
		/// I_type_0x8b8246d4?: '_type_0x8b8246d4' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union TransformSourceUnion(I_type_0x9cca4165?, I_type_0x8b8246d4?);

		/// <remarks>
		/// SoundSource: '_type_0x226d2db5' in Dingo, '_type_0x5b8cc431' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		SoundSourceUnion SoundSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3dcedfc1: 'SettingProvider' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ISettingProvider? _field_0x3dcedfc1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlaybackSettings: 'PlaybackSettingData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IPlaybackSettingData? PlaybackSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackTransformSource: '_type_0x9cca4165' in Dingo, '_type_0x8b8246d4' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		FallbackTransformSourceUnion FallbackTransformSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceCount: 'SettingProvider' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISettingProvider? InstanceCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformSource: '_type_0x9cca4165' in Dingo, '_type_0x8b8246d4' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		TransformSourceUnion TransformSource
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa4699849: 'SettingProvider' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		ISettingProvider? _field_0xa4699849
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc6bd8873: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xc6bd8873
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x82fbf8b7: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x82fbf8b7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForgetOnDestroy: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool ForgetOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceProbability: 'SettingProvider' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISettingProvider? InstanceProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc20d3125: 'SettingProvider' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		ISettingProvider? _field_0xc20d3125
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbb8c915d: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0xbb8c915d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6f4fbbed: 'Boolean' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool _field_0x6f4fbbed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
