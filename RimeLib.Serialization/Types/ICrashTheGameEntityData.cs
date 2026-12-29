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
	/// CrashTheGameEntityData, declared in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICrashTheGameEntityData :
		IEntityData
	{
		/// <remarks>
		/// ActionSequence: 'InputDevicePadButtons[]' in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<InputDevicePadButtons> ActionSequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Timeout: 'Float32' in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float Timeout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Excalibur, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Excalibur, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HangButton: 'InputDevicePadButtons' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		InputDevicePadButtons HangButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CrashButton: 'InputDevicePadButtons' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		InputDevicePadButtons CrashButton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
