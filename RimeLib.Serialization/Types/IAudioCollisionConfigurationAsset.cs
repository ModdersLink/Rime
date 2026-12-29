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
	/// AudioCollisionConfigurationAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IAudioCollisionConfigurationAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of AudioCollisionConfigurationAsset.Rolling, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x912fc192: '_type_0x912fc192' from Dingo.<br/>
		/// I_type_0x31d87a0a: '_type_0x31d87a0a' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union RollingUnion(I_type_0x912fc192, I_type_0x31d87a0a);

		/// <remarks>
		/// Rolling: '_type_0x912fc192' in Dingo, '_type_0x31d87a0a' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { _field_0xd9c65de3: null, Enabled: true } in Dingo, { _field_0x6b74f7fd: null, Enabled: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		RollingUnion Rolling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe3d413b4: '_type_0xb43972ae' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// Default: { Sound: null, _field_0xc40ab16e: 1.0, Enabled: true } in Dingo.<br/>
		/// </remarks>
		I_type_0xb43972ae _field_0xe3d413b4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x012d47e2: '_type_0xb43972ae[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0xb43972ae> _field_0x012d47e2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd2c20110: 'MaterialSoundOverride[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IMaterialSoundOverride> _field_0xd2c20110
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MassOverride: 'AudioCollisionMassOverride' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		AudioCollisionMassOverride MassOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9e76766e: '_type_0x4d35be6d' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// Default: { Sound: null, _field_0xe9bdfd69: 1.0, Enabled: true } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0x4d35be6d _field_0x9e76766e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3c2900de: '_type_0x4d35be6d[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x4d35be6d> _field_0x3c2900de
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2e5ac73d: 'MaterialSoundOverride[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IMaterialSoundOverride> _field_0x2e5ac73d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
