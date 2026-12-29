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
	/// CinebotTransitionData, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICinebotTransitionData :
		ICameraTransition,
		ICinebotBlendData
	{
		/// <remarks>
		/// CinebotTransitionBehaviorData: 'CinebotTransitionBehaviorData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ICinebotTransitionBehaviorData?> CinebotTransitionBehaviorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionType: 'CinebotTransitionType' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		CinebotTransitionType TransitionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendFromShot: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		bool BlendFromShot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Clean: 'Boolean' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: false in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		bool Clean
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloneData: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		bool CloneData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blend: 'CinebotBlendType' in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, Genesis, Jupiter, Roboto, none in NFS12.<br/>
		/// Default: 1 in DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		CinebotBlendType Blend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
