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
	/// TransformedTransform, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface ITransformedTransform :
		ICSMTransformProvider
	{
		/// <remarks>
		/// TransformProvider: 'TransformProvider' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ITransformProvider? TransformProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightMultiply: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool RightMultiply
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AddTranslations: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool AddTranslations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Contact, DAI.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Contact, DAI.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
