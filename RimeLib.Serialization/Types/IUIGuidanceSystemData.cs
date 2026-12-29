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
	/// UIGuidanceSystemData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IUIGuidanceSystemData :
		IDataContainer
	{
		/// <remarks>
		/// InstructionLocString: 'LocalizedString' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ILocalizedString? InstructionLocString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransform: 'LinearTransform' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom.<br/>
		/// </remarks>
		ILinearTransform TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShouldShowTimer: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool ShouldShowTimer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperDefenseMode: 'Boolean' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: false in Incom.<br/>
		/// </remarks>
		bool SuperDefenseMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
