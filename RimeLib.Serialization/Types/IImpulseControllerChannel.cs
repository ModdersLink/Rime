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
	/// ImpulseControllerChannel, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IImpulseControllerChannel
	{
		/// <remarks>
		/// Speed: 'Float32' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 5.0 in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reactions: 'ImpulseControllerReaction[]' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: none in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IList<IImpulseControllerReaction> Reactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseImpulseDirection: 'Boolean' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: true in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		bool UseImpulseDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
