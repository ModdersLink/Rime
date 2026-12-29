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
	/// SocketVFXLocationControl, declared in Beyond, Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Blittable | ValueType in Contact, DAI.<br/>
	/// </remarks>
	public interface ISocketVFXLocationControl
	{
		/// <remarks>
		/// Offset: 'LinearTransform' in Beyond, Contact, DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Contact, DAI.<br/>
		/// </remarks>
		ILinearTransform Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Socket: 'SocketId' in Beyond, Contact.<br/>
		/// Flags: none in Beyond, Blittable in Contact.<br/>
		/// Default: { NameAsset: null, SelectedSocket: 0 } in Beyond, { SelectedSocket: 0 } in Contact.<br/>
		/// </remarks>
		ISocketId Socket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetFromCharacterForward: 'Boolean' in Beyond, Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI.<br/>
		/// Default: false in Beyond, Contact, DAI.<br/>
		/// </remarks>
		bool OffsetFromCharacterForward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAttached: 'Boolean' in Beyond, Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI.<br/>
		/// Default: true in Beyond, Contact, DAI.<br/>
		/// </remarks>
		bool StayAttached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreserveOrientation: 'Boolean' in Beyond, Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI.<br/>
		/// Default: false in Beyond, Contact, DAI.<br/>
		/// </remarks>
		bool PreserveOrientation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachment: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int Attachment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
