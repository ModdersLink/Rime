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
	/// SoundEntityDataTemplate, declared in Contact, PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ISoundEntityDataTemplate :
		ITemplate
	{
		/// <summary>
		/// The type of SoundEntityDataTemplate.Sound, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoundAsset?: 'SoundAsset' from Contact.<br/>
		/// ILegacyBaseSoundAsset?: 'LegacyBaseSoundAsset' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union SoundUnion(ISoundAsset?, ILegacyBaseSoundAsset?);

		/// <remarks>
		/// Sound: 'SoundAsset' in Contact, 'LegacyBaseSoundAsset' in PVZGW3, Roboto.<br/>
		/// Flags: none in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		SoundUnion Sound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MasterAmplitude: 'Float32' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: 1.0 in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		float MasterAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasSound: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: false in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool HasSound
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayOnCreation: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: false in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool PlayOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasPlayOnCreation: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: false in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool HasPlayOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableOnCreation: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: true in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool EnableOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasEnableOnCreation: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: false in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool HasEnableOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForgetOnDestroy: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: false in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool ForgetOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasForgetOnDestroy: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: false in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool HasForgetOnDestroy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasMasterAmplitude: 'Boolean' in Contact, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, PVZGW3, Roboto.<br/>
		/// Default: false in Contact, PVZGW3, Roboto.<br/>
		/// </remarks>
		bool HasMasterAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
