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
	/// SoundEcsComponent, declared in Beyond, Excalibur, Kingston, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
	/// </remarks>
	public interface ISoundEcsComponent :
		IEcsComponent
	{
		/// <remarks>
		/// Asset: 'AssetWithMetadata' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IAssetWithMetadata? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConstructBehavior: 'SoundEcsComponentConstructBehavior' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison, 1 in Kingston, Talladega.<br/>
		/// </remarks>
		SoundEcsComponentConstructBehavior ConstructBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DestructBehavior: 'SoundEcsComponentDestructBehavior' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: 0 in Beyond, Excalibur, Morrison, 1 in Kingston, Talladega.<br/>
		/// </remarks>
		SoundEcsComponentDestructBehavior DestructBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parameters: 'EcsPropertyBagEdit' in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// Default: { Values: null, EditType: 0 } in Beyond, Excalibur, Kingston, Morrison, Talladega.<br/>
		/// </remarks>
		IEcsPropertyBagEdit Parameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetConfigurationOverride: 'SoundConfigurationAsset' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		ISoundConfigurationAsset? AssetConfigurationOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExtendableStoragePrototype: 'EcsPropertyBagEdit' in Beyond, Excalibur, Morrison.<br/>
		/// Flags: AlwaysPersist | Exposed in Beyond, Excalibur, Morrison.<br/>
		/// Default: { Values: null, EditType: 0 } in Beyond, Excalibur, Morrison.<br/>
		/// </remarks>
		IEcsPropertyBagEdit ExtendableStoragePrototype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoundAsset: 'SoundAsset' in Kingston, Talladega.<br/>
		/// Flags: none in Kingston, Talladega.<br/>
		/// </remarks>
		ISoundAsset? SoundAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Handle: 'SoundHandle' in Kingston, Talladega.<br/>
		/// Flags: Blittable in Kingston, Talladega.<br/>
		/// Default: { __InternalHandle: 0 } in Kingston, Talladega.<br/>
		/// </remarks>
		ISoundHandle Handle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
