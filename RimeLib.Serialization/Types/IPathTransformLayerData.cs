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
	/// PathTransformLayerData, declared in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// Default of TransformLayerData.Blendtype: 0 in Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IPathTransformLayerData :
		ITransformLayerData
	{
		/// <remarks>
		/// UpAxis: 'Vec3' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 UpAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachOffset: 'LinearTransform' in Casablanca, Contact, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Contact, Incom, Tunguska, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Contact, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		ILinearTransform AttachOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathEntity: 'GameObjectData' in Casablanca, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: none in Casablanca, Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		IGameObjectData? PathEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimingCurve: 'FloatTrackData' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IFloatTrackData? TimingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceUpright: 'Boolean' in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Contact, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool ForceUpright
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PathEntityGuid: 'Guid' in Contact, Incom, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Incom, Tunguska, Walrus.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Contact, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		Guid PathEntityGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GuidChain: 'Guid[]' in Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: none in Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		IList<Guid> GuidChain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reverse: 'Boolean' in Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// Default: false in Genesis, PVZGW2, Pamplona, Whiteshark.<br/>
		/// </remarks>
		bool Reverse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
