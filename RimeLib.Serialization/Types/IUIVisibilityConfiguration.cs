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
	/// UIVisibilityConfiguration, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Casablanca, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IUIVisibilityConfiguration
	{
		/// <remarks>
		/// LookAtVisibility: 'UIVisibilityValues' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } in Casablanca, { VisibleFar: false, VisibleCritical: false, VisibleClose: false } in Kingston.<br/>
		/// </remarks>
		IUIVisibilityValues LookAtVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visibility: 'UIVisibilityValues' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } in Casablanca, { VisibleFar: false, VisibleCritical: false, VisibleClose: false } in Kingston.<br/>
		/// </remarks>
		IUIVisibilityValues Visibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClippedVisibility: 'UIVisibilityValues' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Kingston.<br/>
		/// Default: { VisibleCritical: false, VisibleClose: false, VisibleFar: false } in Casablanca, { VisibleFar: false, VisibleCritical: false, VisibleClose: false } in Kingston.<br/>
		/// </remarks>
		IUIVisibilityValues ClippedVisibility
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
