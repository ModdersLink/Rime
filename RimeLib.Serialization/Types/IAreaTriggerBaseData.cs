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
	/// AreaTriggerBaseData, declared in Beyond, Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI.<br/>
	/// </remarks>
	public interface IAreaTriggerBaseData :
		ITriggerEntityData
	{
		/// <remarks>
		/// GeometryTransform: 'LinearTransform' in Beyond, Contact, DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Contact, DAI.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in DAI.<br/>
		/// </remarks>
		ILinearTransform GeometryTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdatePass: 'UpdatePass' in Beyond, Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		UpdatePass UpdatePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
