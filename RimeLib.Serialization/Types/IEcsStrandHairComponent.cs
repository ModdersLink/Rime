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
	/// EcsStrandHairComponent, declared in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IEcsStrandHairComponent :
		IEcsComponent
	{
		/// <remarks>
		/// StrandHairBind: 'StrandHairBindAsset' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IStrandHairBindAsset? StrandHairBind
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EcsStrandHairComponentAsset: 'EcsStrandHairComponentAsset' in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IEcsStrandHairComponentAsset? EcsStrandHairComponentAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeshEntity: 'EcsEntityHandle' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Default: { State: 0 } in FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		IEcsEntityHandle MeshEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
